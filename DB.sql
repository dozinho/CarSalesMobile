-- Create new database for Blazor application
CREATE DATABASE IF NOT EXISTS car_sales_blazor
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

-- Grant permissions to cars_app user
GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, ALTER, DROP, INDEX ON car_sales_blazor.* TO 'cars_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, ALTER, DROP, INDEX ON car_sales_blazor.* TO 'cars_app'@'%';
GRANT ALL PRIVILEGES ON car_sales_blazor.* TO 'cars_app'@'localhost';
GRANT ALL PRIVILEGES ON car_sales_blazor.* TO 'cars_app'@'%';
FLUSH PRIVILEGES;

-- update-database