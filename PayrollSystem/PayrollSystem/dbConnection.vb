Imports System.Data.SqlClient
Module dbConnection
    'Public ConStr As String = "Data Source=dnsnetwork.database.windows.net;
    '                                 Database=PayrollDB;
    '                                 User ID=dnsadmin;
    '                                 Password=@dminWil_1994"
    Public ConStr As String = "Data Source=SANTIALOR;
                                     Database=PayrollDB;
                                     User ID=sa;
                                     Password=P@55w0rd"
    Public reader As SqlDataReader
    Public com As New SqlCommand
    Public con As SqlConnection
    Public query As String
    Public EmpID As String
    Public qryFilter As String

End Module
