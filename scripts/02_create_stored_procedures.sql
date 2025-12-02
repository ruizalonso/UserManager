-- Procedure to create a user
CREATE OR REPLACE PROCEDURE sp_User_Create(
    IN p_Name VARCHAR,
    IN p_Phone VARCHAR,
    IN p_Address VARCHAR,
    IN p_CountryId INT,
    IN p_DepartmentId INT,
    IN p_MunicipalityId INT,
    INOUT p_Id INT DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO "Users" ("Name", "Phone", "Address", "CountryId", "DepartmentId", "MunicipalityId")
    VALUES (p_Name, p_Phone, p_Address, p_CountryId, p_DepartmentId, p_MunicipalityId)
    RETURNING "Id" INTO p_Id;
END;
$$;

-- Function to get all users
CREATE OR REPLACE FUNCTION sp_User_GetAll()
RETURNS TABLE (
    "Id" INT,
    "Name" VARCHAR,
    "Phone" VARCHAR,
    "Address" VARCHAR,
    "CountryId" INT,
    "DepartmentId" INT,
    "MunicipalityId" INT,
    "CountryName" VARCHAR,
    "DepartmentName" VARCHAR,
    "MunicipalityName" VARCHAR
)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT 
        u."Id", u."Name", u."Phone", u."Address", 
        u."CountryId", u."DepartmentId", u."MunicipalityId",
        c."Name" as "CountryName",
        d."Name" as "DepartmentName",
        m."Name" as "MunicipalityName"
    FROM "Users" u
    JOIN "Countries" c ON u."CountryId" = c."Id"
    JOIN "Departments" d ON u."DepartmentId" = d."Id"
    JOIN "Municipalities" m ON u."MunicipalityId" = m."Id";
END;
$$;

-- Function to get user by ID
CREATE OR REPLACE FUNCTION sp_User_GetById(p_Id INT)
RETURNS TABLE (
    "Id" INT,
    "Name" VARCHAR,
    "Phone" VARCHAR,
    "Address" VARCHAR,
    "CountryId" INT,
    "DepartmentId" INT,
    "MunicipalityId" INT,
    "CountryName" VARCHAR,
    "DepartmentName" VARCHAR,
    "MunicipalityName" VARCHAR
)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT 
        u."Id", u."Name", u."Phone", u."Address", 
        u."CountryId", u."DepartmentId", u."MunicipalityId",
        c."Name" as "CountryName",
        d."Name" as "DepartmentName",
        m."Name" as "MunicipalityName"
    FROM "Users" u
    JOIN "Countries" c ON u."CountryId" = c."Id"
    JOIN "Departments" d ON u."DepartmentId" = d."Id"
    JOIN "Municipalities" m ON u."MunicipalityId" = m."Id"
    WHERE u."Id" = p_Id;
END;
$$;

-- Procedure to delete user
CREATE OR REPLACE PROCEDURE sp_User_Delete(IN p_Id INT)
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM "Users" WHERE "Id" = p_Id;
END;
$$;

-- Function to get all countries
CREATE OR REPLACE FUNCTION sp_GetCountries()
RETURNS TABLE ("Id" INT, "Name" VARCHAR)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY SELECT c."Id", c."Name" FROM "Countries" c;
END;
$$;

-- Function to get departments by country
CREATE OR REPLACE FUNCTION sp_GetDepartmentsByCountry(p_CountryId INT)
RETURNS TABLE ("Id" INT, "Name" VARCHAR, "CountryId" INT)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY SELECT d."Id", d."Name", d."CountryId" FROM "Departments" d WHERE d."CountryId" = p_CountryId;
END;
$$;

-- Function to get municipalities by department
CREATE OR REPLACE FUNCTION sp_GetMunicipalitiesByDepartment(p_DepartmentId INT)
RETURNS TABLE ("Id" INT, "Name" VARCHAR, "DepartmentId" INT)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY SELECT m."Id", m."Name", m."DepartmentId" FROM "Municipalities" m WHERE m."DepartmentId" = p_DepartmentId;
END;
$$;

-- Procedure to update user
CREATE OR REPLACE PROCEDURE sp_User_Update(
    IN p_Id INT,
    IN p_Name VARCHAR,
    IN p_Phone VARCHAR,
    IN p_Address VARCHAR,
    IN p_CountryId INT,
    IN p_DepartmentId INT,
    IN p_MunicipalityId INT
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE "Users"
    SET "Name" = p_Name,
        "Phone" = p_Phone,
        "Address" = p_Address,
        "CountryId" = p_CountryId,
        "DepartmentId" = p_DepartmentId,
        "MunicipalityId" = p_MunicipalityId
    WHERE "Id" = p_Id;
END;
$$;
