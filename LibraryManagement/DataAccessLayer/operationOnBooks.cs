using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace LibraryManagement.DataAccessLayer
{
    class operationOnBooks
    {
        public DataTable GetAllCategories()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "SELECT *FROM CATEGORIES;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public int AddNewContact(int CategoryId, string CategoryName)
        {
            //this function will return the new contact id if succeeded and -1 if not.
            int ContactID = -1;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"INSERT INTO  CATEGORIES(ID, CategoryName)
                             VALUES (@CategoryId, @CategoryName);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CategoryName", CategoryName);
            command.Parameters.AddWithValue("@CategoryId", CategoryId);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null)
                {
                    ContactID = Convert.ToInt32(result.ToString());
                }
            }

            catch { }

            finally
            {
                connection.Close();
            }


            return ContactID;
        }

        public bool UpdateContact(int ID, string CategoryName)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"update CATEGORIES 
                             set CategoryName = @CategoryName
                             where ID = @ID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CategoryName", CategoryName);
            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public bool DeleteContact(int ID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"Delete CATEGORIES 
                                where ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }
            finally
            {

                connection.Close();

            }

            return (rowsAffected > 0);

        }

        public DataTable SearchCategories(string CategoryName)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);
            string query = @"select *from CATEGORIES where CategoryName like '%' + @CategoryName + '%';";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CategoryName", CategoryName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public void OrderCategories()
        {

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"DECLARE @Maxid INT 
                             SELECT @Maxid = MAX (ID) FROM CATEGORIES

                             UPDATE CATEGORIES SET ID = RowNumber 
                             from 
                             (
                             SELECT ID, ROW_NUMBER() OVER (ORDER BY ID) AS RowNumber
                                                                     FROM CATEGORIES
                             ) AS subquery
                             WHERE CATEGORIES.ID = subquery.ID;
                             DBCC CHECKIDENT ('CATEGORIES', RESEED, @Maxid);";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }
        }

        public bool IsCategoryIDExist(int ID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = "SELECT *FROM CATEGORIES WHERE ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;
                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch { }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public int AddNewBooks(int ID, string Title, string Author, string Categories, string Price, string Date, int Rate, string Cover)
        {
            //this function will return the new contact id if succeeded and -1 if not.
            int ContactID = -1;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"INSERT INTO  Books(ID, Title, Author, Category, Price, Date ,Rate , Cover)
                             VALUES (@ID, @Title, @Author, @Categories, @Price, @Date, @Rate, @Cover);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Author", Author);
            command.Parameters.AddWithValue("@Categories", Categories);
            command.Parameters.AddWithValue("@Price", Price);
            command.Parameters.AddWithValue("@Date", Date);
            command.Parameters.AddWithValue("@Rate", Rate);
            command.Parameters.AddWithValue("@Cover", Cover);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null)
                {
                    ContactID = Convert.ToInt32(result.ToString());
                }
            }

            catch { }

            finally
            {
                connection.Close();
            }


            return ContactID;
        }

        public DataTable GetAllBooks()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "SELECT *FROM Books;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public void OrderBooks()
        {

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"DECLARE @Maxid INT 
                             SELECT @Maxid = MAX (ID) FROM Books

                             UPDATE Books SET ID = RowNumber 
                             from 
                             (
                             SELECT ID, ROW_NUMBER() OVER (ORDER BY ID) AS RowNumber
                                                                     FROM Books
                             ) AS subquery
                             WHERE Books.ID = subquery.ID;
                             DBCC CHECKIDENT ('Books', RESEED, @Maxid);";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }
        }

        public bool IsBooksIDExist(int ID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = "SELECT *FROM Books WHERE ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;
                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch { }
            finally
            {
                connection.Close();
            }
            return isFound;
        }
        public DataTable GetAllBooksCategory()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = @"SELECT CategoryName from CATEGORIES;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public bool UpdateBooks(int ID, string Title, string Author, string Category, string Price, string Date, int Rate, string Cover)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"update Books 
                  set  Title = @Title,
                  Author = @Author,
                  Category = @Category,
                  Price = @Price,
                  Date =  @Date,
                  Rate = @Rate,
                  Cover = @Cover
                  where ID = @ID;";


            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Author", Author);
            command.Parameters.AddWithValue("@Category", Category);
            command.Parameters.AddWithValue("@Price", Price);
            command.Parameters.AddWithValue("@Date", Date);
            command.Parameters.AddWithValue("@Rate", Rate);
            command.Parameters.AddWithValue("@Cover", Cover);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public bool DeleteBooks(int ID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"Delete Books 
                                where ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }
            finally
            {

                connection.Close();

            }

            return (rowsAffected > 0);

        }

        public DataTable GetAllCategoriesByID(int ID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "SELECT *FROM Books where ID = @ID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable SearchBooks(string Title)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);
            string query = @"select *from Books where Title like '%' + @Title + '%';";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Title", Title);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable GetAllStudents()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "SELECT *FROM Students;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public void OrderStudents()
        {

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"DECLARE @Maxid INT 
                             SELECT @Maxid = MAX (ID) FROM Students

                             UPDATE Students SET ID = RowNumber 
                             from 
                             (
                             SELECT ID, ROW_NUMBER() OVER (ORDER BY ID) AS RowNumber
                                                                     FROM Students
                             ) AS subquery
                             WHERE Students.ID = subquery.ID;
                             DBCC CHECKIDENT ('Students', RESEED, @Maxid);";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }
        }

        public bool IsStudentsIDExist(int ID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = "SELECT *FROM Students WHERE ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;
                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch { }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public int AddNewStudents(int ID, string Name, string Location, string Phone, string Email, string School, string Dept, string Cover)
        {
            int ContactID = -1;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"insert into Students (ID, Name, Location, phone, Email, School, Dept, Cover)
                                           values (@ID, @Name, @Location, @Phone, @Email, @School, @Dept, @Cover);
                                                  SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Location", Location);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@School", School);
            command.Parameters.AddWithValue("@Dept", Dept);
            command.Parameters.AddWithValue("@Cover", Cover);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null)
                {
                    ContactID = Convert.ToInt32(result.ToString());
                }
            }

            catch { }
            finally
            {
                connection.Close();
            }


            return ContactID;
        }

        public bool UpdateStudents(int ID, string Name, string Location, string phone, string Email, string School, string Dept, string Cover)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"update Students  set Name = @Name,
                                 Location = @Location,
                                 phone = @phone,
                                 Email = @Email,
                                 School =@School,
                                 Dept = @Dept,
                                 Cover = @Cover
                                 where ID = @ID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Location", Location);
            command.Parameters.AddWithValue("@phone", phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@School", School);
            command.Parameters.AddWithValue("@Dept", Dept);
            command.Parameters.AddWithValue("@Cover", Cover);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public bool DeleteStudents(int ID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"Delete Students 
                                where ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }
            finally
            {

                connection.Close();

            }

            return (rowsAffected > 0);

        }

        public DataTable SearchStudents(string Name)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);
            string query = @"select *from Students where Name like '%' + @Name + '%';";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", Name);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable GetAllBookSell()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "SELECT *FROM BookSell;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public void OrderBookSell()
        {

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"DECLARE @Maxid INT 
                             SELECT @Maxid = MAX (ID) FROM BookSell

                             UPDATE BookSell SET ID = RowNumber 
                             from 
                             (
                             SELECT ID, ROW_NUMBER() OVER (ORDER BY ID) AS RowNumber
                                                                     FROM BookSell
                             ) AS subquery
                             WHERE BookSell.ID = subquery.ID;
                             DBCC CHECKIDENT ('BookSell', RESEED, @Maxid);";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }
        }

        public DataTable GetAllIDAndNameForStudent()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "SELECT ID, Name FROM Students;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable GetAllIDAndTitleForBooks()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);
            string query = @"select ID, Title from Books;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public int AddNewSell(int ID, string StudentName, string BooksTitle, string Price, string BookDate)
        {
            int ContactID = -1;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"insert into BookSell(ID, StudentName, BooksTitle, Price, BookDate) 
                                          values (@ID, @StudentName, @BooksTitle, @Price, @BookDate);
                                          SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@StudentName", StudentName);
            command.Parameters.AddWithValue("@BooksTitle", BooksTitle);
            command.Parameters.AddWithValue("@Price", Price);
            command.Parameters.AddWithValue("@BookDate", BookDate);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null)
                {
                    ContactID = Convert.ToInt32(result.ToString());
                }
            }

            catch { }
            finally
            {
                connection.Close();
            }


            return ContactID;
        }

        public bool IsBookSellIDExist(int ID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = "SELECT *FROM BookSell WHERE ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;
                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch { }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public DataTable GetIDAndNameForStudent(string Name)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "select ID, Name from Students where Name = @Name;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", Name);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable GetIDAndTitleForBooks(string Title)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "SELECT ID, Title FROM Books where Title = @Title;";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Title", Title);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public bool UpdateBookSell(int ID, string StudentName, string BooksTitle, string Price, string BookDate)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"update BookSell  
                                 set StudentName = @StudentName,
                                 BooksTitle = @BooksTitle,
                                 Price = @Price,
                                 BookDate = @BookDate
                                 where ID = @ID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@StudentName", StudentName);
            command.Parameters.AddWithValue("@BooksTitle", BooksTitle);
            command.Parameters.AddWithValue("@Price", Price);
            command.Parameters.AddWithValue("@BookDate", BookDate);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public bool DeleteBookSell(int ID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"Delete BookSell 
                                where ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }
            finally
            {

                connection.Close();

            }

            return (rowsAffected > 0);

        }

        public DataTable SearchSeller(string Name)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);
            string query = @"select ID, Name from Students where Name like '%' + @Name + '%';";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", Name);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable SearchBooker(string Title)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);
            string query = @"select ID, Title from Books where Title like '%' + @Title + '%';";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Title", Title);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable SearchBookSell(string StudentName)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);
            string query = @"select *from BookSell where StudentName like '%' + @StudentName + '%';";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentName", StudentName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public void OrderBookBorrow()
        {

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"DECLARE @Maxid INT 
                             SELECT @Maxid = MAX (ID) FROM BookBorrow

                             UPDATE BookBorrow SET ID = RowNumber 
                             from 
                             (
                             SELECT ID, ROW_NUMBER() OVER (ORDER BY ID) AS RowNumber
                                                                     FROM BookBorrow
                             ) AS subquery
                             WHERE BookBorrow.ID = subquery.ID;
                             DBCC CHECKIDENT ('BookBorrow', RESEED, @Maxid);";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }
        }

        public DataTable GetAllBookBorrow()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "SELECT *FROM BookBorrow;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public bool IsBookBorrowIDExist(int ID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = "select *from BookBorrow WHERE ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;
                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch { }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public int AddNewBookBorrow(int ID, string Name, string Title, string Date1, string Date2, string Price)
        {
            int ContactID = -1;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"insert into BookBorrow(ID, Name, Title, Date1, Date2, Price) 
                                          values (@ID, @Name, @Title, @Date1, @Date2, @Price) ;
                                          SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Date1", Date1);
            command.Parameters.AddWithValue("@Date2", Date2);
            command.Parameters.AddWithValue("@Price", Price);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null)
                {
                    ContactID = Convert.ToInt32(result.ToString());
                }
            }

            catch { }
            finally
            {
                connection.Close();
            }


            return ContactID;
        }

        public bool UpdateBookBorrow(int ID, string Name, string Title, string Date1, string Date2, string Price)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"update BookBorrow  
                                 set Name = @Name,
                                 Title = @Title,
                                 Date1 = @Date1,
                                 Date2 = @Date2,
                                 Price = @Price
                                 where ID = @ID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Date1", Date1);
            command.Parameters.AddWithValue("@Date2", Date2);
            command.Parameters.AddWithValue("@Price", Price);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public bool DeleteBookBorrow(int ID)
        {



            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"delete BookBorrow where ID = @ID;
";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }
            finally
            {

                connection.Close();

            }

            return (rowsAffected > 0);

        }

        public DataTable SearchBookBorrow(string Name)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);
            string query = @"select *from BookBorrow where Name like '%' + @Name + '%';";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", Name);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public void OrderUsers()
        {

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"DECLARE @Maxid INT 
                             SELECT @Maxid = MAX (ID) FROM Users

                             UPDATE Users SET ID = RowNumber 
                             from 
                             (
                             SELECT ID, ROW_NUMBER() OVER (ORDER BY ID) AS RowNumber
                                                                     FROM Users
                             ) AS subquery
                             WHERE Users.ID = subquery.ID;
                             DBCC CHECKIDENT ('Users', RESEED, @Maxid);";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }
        }

        public DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "SELECT *FROM USers;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public int AddNewUser(int ID, string FullName, string UserName, string PassWord, string TypeOfUser, int Permission)
        {
            int ContactID = -1;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"insert into Users(ID, FullName, UserName, PassWord, TypeOfUser, Permission) 
                                          values (@ID, @FullName, @UserName, @PassWord, @TypeOfUser, @Permission) ;
                                          SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@FullName", FullName);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@PassWord", PassWord);
            command.Parameters.AddWithValue("@TypeOfUser", TypeOfUser);
            command.Parameters.AddWithValue("@Permission", Permission);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null)
                {
                    ContactID = Convert.ToInt32(result.ToString());
                }
            }

            catch { }
            finally
            {
                connection.Close();
            }


            return ContactID;
        }

        public bool UpdateUser(int ID, string FullName, string UserName, string PassWord, string TypeOfUser, int Permission)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"update Users  
                                 set FullName = @FullName,
                                 UserName = @UserName,
                                 PassWord = @PassWord,
                                 TypeOfUser = @TypeOfUser,
                                 Permission = @Permission
                                 where ID = @ID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@FullName", FullName);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@PassWord", PassWord);
            command.Parameters.AddWithValue("@TypeOfUser", TypeOfUser);
            command.Parameters.AddWithValue("@Permission", Permission);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public bool DeleteUser(int ID)
        {



            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = @"delete Users where ID = @ID;
";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }
            catch { }
            finally
            {

                connection.Close();

            }

            return (rowsAffected > 0);

        }

        public bool IsUsersIDExist(int ID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);

            string query = "SELECT *FROM Users WHERE ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;
                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch { }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public DataTable SearchUsers(string FullName)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);
            string query = @"select *from Users where FullName like '%' + @FullName + '%';";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FullName", FullName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable GetUserNameAndPassword(string UserName, string PassWord)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = @"select FullName, UserName, PassWord, TypeOfUser, Permission from Users 
                             where UserName = @UserName And PassWord = @PassWord;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@PassWord", PassWord);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }


        public DataTable CountOfBookSell()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "select count(*) as CountOfSells from BookSell;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable CountOfBookBorrow()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "select count(*) as CountOfBookBorrow from BookBorrow;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable CountOfBooks()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "select count(*) as CountOfBooks from Books;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable CountOfCategories()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "select count(*) as CountOfCategories from CATEGORIES;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable CountOfStudents()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "select count(*) as CountOfStudents from Students;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public DataTable CountOfUsers()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(StringConnection.stringConnection);


            string query = "select count(*) as CountOfUsers from Users;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return dt;
        }
    }
}
