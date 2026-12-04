using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

namespace TravelPlans.Data
{
    public static class DbHelper
    {
        private static string _cachedConnectionString = null;
        private static readonly object _syncLock = new object();

        public static string GetConnectionString()
        {
            if (_cachedConnectionString != null)
                return _cachedConnectionString;

            lock (_syncLock)
            {
                if (_cachedConnectionString != null)
                    return _cachedConnectionString;

                // 1. Try config connection string
                ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["TravelPlansDB"];
                string connStr = setting != null ? setting.ConnectionString : null;

                if (!string.IsNullOrEmpty(connStr))
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connStr))
                        {
                            conn.Open();
                            _cachedConnectionString = connStr;
                            return _cachedConnectionString;
                        }
                    }
                    catch
                    {
                        // Fallback below
                    }
                }

                // 2. Try App_Data AttachDbFilename fallback
                try
                {
                    string dataDir = HttpContext.Current != null
                        ? HttpContext.Current.Server.MapPath("~/App_Data/TravelPlans.mdf")
                        : @"C:\Khushal figma\TravelPlans\App_Data\TravelPlans.mdf";

                    string fallback = string.Format(@"Data Source=(localdb)\MSSQLLocalDB;AttachDbFilename={0};Integrated Security=True;MultipleActiveResultSets=True;", dataDir);
                    using (SqlConnection conn = new SqlConnection(fallback))
                    {
                        conn.Open();
                        _cachedConnectionString = fallback;
                        return _cachedConnectionString;
                    }
                }
                catch
                {
                    // 3. Final default
                    _cachedConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TravelPlansDB;Integrated Security=True;MultipleActiveResultSets=True;";
                    return _cachedConnectionString;
                }
            }
        }

        public static DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        foreach (var p in parameters)
                        {
                            cmd.Parameters.Add(p ?? new SqlParameter());
                        }
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static DataRow GetDataRow(string query, params SqlParameter[] parameters)
        {
            DataTable dt = ExecuteQuery(query, parameters);
            return (dt.Rows.Count > 0) ? dt.Rows[0] : null;
        }

        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        foreach (var p in parameters)
                        {
                            cmd.Parameters.Add(p ?? new SqlParameter());
                        }
                    }
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        foreach (var p in parameters)
                        {
                            cmd.Parameters.Add(p ?? new SqlParameter());
                        }
                    }
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
