SELECT TABLE_NAME, COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME IN ('Users','Bookings','TourPackages','Destinations','TourCategories','SavedTours')
AND COLUMN_NAME IN ('LastLoginAt','Country','PhoneNumber','IsActive','JoinedAt','UpdatedAt','HeroImagePath','BadgeLabel','DiscountPercent','ShortDesc','LongDesc','Region','Icon','SavedAt','CreatedAt','RoleId')
ORDER BY TABLE_NAME, COLUMN_NAME;
