create table Exams(
    ExamId int identity(1,1) primary key  not null,
    Name varchar(100),
    AnalysisId int not null,
    State int not null,
      AuditCreateDate datetime2(7) not null,
    FOREIGN KEY (AnalysisId) references Analysis(AnalysisId)
)

Go

create   procedure uspAnalysisChangeState
(
    @AnalysisId int,
    @State int
)
  as
begin
    UPDATE Analysis
    SET State = @State
    WHERE AnalysisId = @AnalysisId
end
go

create procedure uspExamChangeState
(
    @ExamId int,
      @State int
)
  as
begin
    Update Exams
    SET State = @State
    where ExamId = @ExamId
end
go


create procedure  uspExamList
as
begin
    Select
        ex.ExamId,
        ex.Name,
        A.Name Analysis,
        ex.AuditCreateDate,
        CASE ex.State when 1 then 'ACTIVO'
            ELSE 'INACTIVO'
        END StateExam
    from Exams ex
    Inner Join Analysis A
    on ex.AnalysisId = a.AnalysisId
end

go

EXEC uspExamList;
Exec uspAnalysisList;


create procedure  uspExamById
    @ExamId int
as
begin
    SELECT
        ex.ExamId,
        ex.Name,
        ex.AnalysisId
    FROM Exams ex
    WHERE  ex.ExamId = @ExamId
end
go


EXEC uspExamById 1;

create procedure  uspExamRegister(
    @Name varchar(100),
    @AnalysisId int
)
as
begin
    insert into  Exams
        (
            Name,
            AnalysisId,
            State,
            AuditCreateDate
        )
    values (@Name, @AnalysisId, 1, getdate())
end
go

create procedure uspExamEdit
(
    @ExamId int,
    @Name varchar(100),
    @AnalysisId int
)
as
begin
    update Exams
    SET  Name = @Name,
         AnalysisId = @AnalysisId
    WHERE  ExamId = @ExamId
end
go
create or alter procedure uspExamRemove
(
    @ExamId int
)
as
begin
    delete from Exams
    where ExamId = @ExamId
end;
go

create table DocumentTypes
(
      DocumentTypeId int identity(1,1) primary key  not null,
      Document varchar(50),
      State int
)


  create  table  TypeAge
(
      TypeAgeId int identity(1,1) primary key not null,
      TypeAge varchar(15),
      State int
)
  create  table Gender
(
      GenderId int identity(1,1) primary key not null,
      Gender varchar(50),
      State int
)
  create  table Patients
(
      PatientId int identity(1,1) primary key not null ,
      Names varchar(100),
      LastName varchar(50),
      MotherMaidenName varchar(40),
      DocumentNumber varchar(25),
      DocumentTypeId int,
      Phone varchar(15),
      TypeAgeId int,
      Age int,
      GenderId int,
      State int,
      AuditCreateDate datetime2(7),
    foreign key (DocumentTypeId) references  DocumentTypes(DocumentTypeId),
    foreign key (TypeAgeId ) references TypeAge(TypeAgeId),
    foreign key (GenderId) references Gender(GenderId)
)

go

create or alter procedure  uspPatientList
as
begin
    select
        pa.PatientId,
        pa.Names,
        CONCAT_WS(' ', pa.LastName, pa.MotherMaidenName) Surnames,
        dt.Document DocumentType,
        pa.Phone,
        CONCAT_WS('', pa.Age , ta.TypeAge) Age,
        g.Gender,
        Case pa.State
            WHEN 1 THEN  'ACTIVO'
            ELSE 'INACTIVO'
        END StatePatient,
        pa.AuditCreateDate
    from Patients pa
    inner join DocumentTypes dt
    on pa.DocumentTypeId = dt.DocumentTypeId
    inner join Gender g
    on pa.GenderId = g.GenderId
    inner join TypeAge ta
    on pa.TypeAgeId = ta.TypeAgeId
end

go

exec uspPatientList;
drop table Patients;


INSERT INTO DocumentTypes (Document, State) VALUES
                                                ('DNI', 1),
                                                ('Pasaporte', 1),
                                                ('Carnet de Extranjería', 1),
                                                ('RUC', 1),
                                                ('Partida de Nacimiento', 1);

INSERT INTO TypeAge (TypeAge, State) VALUES
                                         ('Años', 1),
                                         ('Meses', 1),
                                         ('Días', 1);


INSERT INTO Gender (Gender, State) VALUES
                                       ('Masculino', 1),
                                       ('Femenino', 1),
                                       ('Otro', 1);


INSERT INTO Patients (
    Names,
    LastName,
    MotherMaidenName,
    DocumentNumber,
    DocumentTypeId,
    Phone,
    TypeAgeId,
    Age,
    GenderId,
    State,
    AuditCreateDate
) VALUES
      (
            'Juan Carlos',
          'Pérez',
          'García',
          '12345678',
          1, -- DNI
          '987654321',
          1, -- Años
          35,
          1, -- Masculino
          1,
          GETDATE()
        ),

      (
            'María Elena',
          'López',
          'Rodríguez',
          '87654321',
          1, -- DNI
          '912345678',
          1, -- Años
          28,
          2, -- Femenino
          1,
          GETDATE()
        ),

      (
            'Carlos Alberto',
          'Ramírez',
          'Sánchez',
          'P12345678',
          2, -- Pasaporte
          '998877665',
          1, -- Años
          42,
          1, -- Masculino
          1,
          GETDATE()
        ),

      (
            'Sofía Isabella',
          'González',
          'Martínez',
          'CE123456',
          3, -- Carnet de Extranjería
          '965432178',
          2, -- Meses
          8,
          2, -- Femenino
          1,
          GETDATE()
        ),

      (
            'Luis Fernando',
          'Torres',
          'Vega',
          '99887766',
          1, -- DNI
          '987123456',
          3, -- Días
          15,
          1, -- Masculino
          1,
          GETDATE()
        );


SELECT
    p.PatientId,
    p.Names + ' ' + p.LastName + ' ' + p.MotherMaidenName AS NombreCompleto,
    p.DocumentNumber AS NumeroDocumento,
    dt.Document AS TipoDocumento,
    p.Phone AS Telefono,
    p.Age AS Edad,
    ta.TypeAge AS TipoEdad,
    g.Gender AS Genero,
    p.AuditCreateDate AS FechaRegistro
  FROM Patients p
         INNER JOIN DocumentTypes dt ON p.DocumentTypeId = dt.DocumentTypeId
         INNER JOIN TypeAge ta ON p.TypeAgeId = ta.TypeAgeId
         INNER JOIN Gender g ON p.GenderId = g.GenderId
WHERE p.State = 1;



