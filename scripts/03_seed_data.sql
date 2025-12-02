-- Seed Countries
INSERT INTO "Countries" ("Name") VALUES ('Colombia');
INSERT INTO "Countries" ("Name") VALUES ('Peru');

-- Seed Departments (Colombia)
INSERT INTO "Departments" ("Name", "CountryId") VALUES ('Antioquia', 1);
INSERT INTO "Departments" ("Name", "CountryId") VALUES ('Cundinamarca', 1);

-- Seed Departments (Peru)
INSERT INTO "Departments" ("Name", "CountryId") VALUES ('Lima', 2);
INSERT INTO "Departments" ("Name", "CountryId") VALUES ('Cusco', 2);

-- Seed Municipalities (Antioquia)
INSERT INTO "Municipalities" ("Name", "DepartmentId") VALUES ('Medellín', 1);
INSERT INTO "Municipalities" ("Name", "DepartmentId") VALUES ('Envigado', 1);

-- Seed Municipalities (Cundinamarca)
INSERT INTO "Municipalities" ("Name", "DepartmentId") VALUES ('Bogotá', 2);
INSERT INTO "Municipalities" ("Name", "DepartmentId") VALUES ('Soacha', 2);

-- Seed Municipalities (Lima)
INSERT INTO "Municipalities" ("Name", "DepartmentId") VALUES ('Lima', 3);
INSERT INTO "Municipalities" ("Name", "DepartmentId") VALUES ('Miraflores', 3);

-- Seed Municipalities (Cusco)
INSERT INTO "Municipalities" ("Name", "DepartmentId") VALUES ('Cusco', 4);
