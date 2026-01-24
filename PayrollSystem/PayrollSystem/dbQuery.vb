Module dbQuery

    '########################################################################################################################

    Public FPVerification As String = "SELECT a.[EmpID]
                                             ,a.[FPID]
                                             ,a.[PicID]
	                                         ,(b.FirstName +' '+ b.LastName) as EmpName
	                                         ,c.PositionName
                                             ,b.EmployeeID
                                       FROM [dbo].[EmployeeBiometrics] a
                                       INNER JOIN Employees b ON a.EmpID = b.EmployeeCode
                                       INNER JOIN Positions c ON b.PositionID = c.PositionID"

    '########################################################################################################################

    Public FPEnroll As String = "DELETE FROM dbo.EmployeeBiometrics 
                                 WHERE EmpID = @EmpID;

                                 INSERT INTO dbo.EmployeeBiometrics 
                                          (EmpID
                                          ,FPID
                                          ,PicID) 
                                 VALUES 
                                           (@EmpID
                                          ,@FPID
                                          ,@photo)"

    '########################################################################################################################

    Public GetColumns As String = "SELECT COLUMN_NAME
                                   FROM INFORMATION_SCHEMA.COLUMNS
                                   WHERE TABLE_NAME = @Table;"

    '########################################################################################################################

    Public QryGetDefaultVal As String = "SELECT @ColName FROM @TableName ;"

    '########################################################################################################################

    Public InsertData As String = "INSERT INTO @TableName () Values ()"

    '########################################################################################################################

    Public GetDashBoard As String = "With Logs as ( 
                                                Select 
                                                       (Select Count(*) FROM Employees) as TotalEmployees
                                                	   ,(SELECT COUNT(DISTINCT EmpCode) FROM EmployeeLogs 
                                                	     Where LogDate =  FORMAT(GETDATE(), 'yyyy-MM-dd') ) as TotalHeadCount
                                                )
                                  SELECT 
                                  		TotalEmployees
                                  		,TotalHeadCount
                                  		,TotalEmployees - TotalHeadCount as TotalAbsent
                                  FROM Logs "



    '########################################################################################################################

    Public GetEmployeeRecords As String = " SELECT [EmployeeID]
                                                  ,[EmployeeCode]
                                                  ,[FirstName]
                                                  ,[LastName]
                                                  ,[MiddleName]
                                                  ,FORMAT([BirthDate], 'yyyy-MM-dd') as [BirthDate]
                                                  ,[Gender]
                                                  ,[Address]
                                                  ,[ContactNo]
                                                  ,[Email]
                                                  ,FORMAT([HireDate], 'yyyy-MM-dd') as [HireDate]
                                                  ,[EmploymentStatus]
                                                  ,b.DepartmentName as [Department]
                                                  ,c.PositionName as [Position]
                                                  ,d.GradeName as [Salary Grade]
                                                  ,a.Active
                                              FROM [dbo].[Employees] a
                                              INNER JOIN Departments b on a.DepartmentID=b.DepartmentID
                                              INNER JOIN Positions c on a.PositionID = c.PositionID
                                              INNER JOIN SalaryGrades d on a.SalaryGradeID = d.SalaryGradeID"

    '########################################################################################################################

    Public QryAttendance As String = " SELECT [EmployeeID]
                                                  ,[EmployeeCode]
                                                  ,[FirstName]
                                                  ,[LastName]
                                                  ,[MiddleName]
                                                  ,FORMAT([BirthDate], 'yyyy-MM-dd') as [BirthDate]
                                                  ,[Gender]
                                                  ,[Address]
                                                  ,[ContactNo]
                                                  ,[Email]
                                                  ,FORMAT([HireDate], 'yyyy-MM-dd') as [HireDate]
                                                  ,[EmploymentStatus]
                                                  ,b.DepartmentName as [Department]
                                                  ,c.PositionName as [Position]
                                                  ,d.GradeName as [Salary Grade]
                                              FROM [dbo].[Employees] a
                                              INNER JOIN Departments b on a.DepartmentID=b.DepartmentID
                                              INNER JOIN Positions c on a.PositionID = c.PositionID
                                              INNER JOIN SalaryGrades d on a.SalaryGradeID = d.SalaryGradeID"
End Module
