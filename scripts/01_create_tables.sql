-- Create Countries table
CREATE TABLE IF NOT EXISTS "Countries" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL
);

-- Create Departments table
CREATE TABLE IF NOT EXISTS "Departments" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "CountryId" INT NOT NULL,
    CONSTRAINT "FK_Departments_Countries" FOREIGN KEY ("CountryId") REFERENCES "Countries" ("Id") ON DELETE CASCADE
);

-- Create Municipalities table
CREATE TABLE IF NOT EXISTS "Municipalities" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "DepartmentId" INT NOT NULL,
    CONSTRAINT "FK_Municipalities_Departments" FOREIGN KEY ("DepartmentId") REFERENCES "Departments" ("Id") ON DELETE CASCADE
);

-- Create Users table
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(200) NOT NULL,
    "Phone" VARCHAR(20) NOT NULL,
    "Address" VARCHAR(255) NOT NULL,
    "CountryId" INT NOT NULL,
    "DepartmentId" INT NOT NULL,
    "MunicipalityId" INT NOT NULL,
    CONSTRAINT "FK_Users_Countries" FOREIGN KEY ("CountryId") REFERENCES "Countries" ("Id"),
    CONSTRAINT "FK_Users_Departments" FOREIGN KEY ("DepartmentId") REFERENCES "Departments" ("Id"),
    CONSTRAINT "FK_Users_Municipalities" FOREIGN KEY ("MunicipalityId") REFERENCES "Municipalities" ("Id")
);
