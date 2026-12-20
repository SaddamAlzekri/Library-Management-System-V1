using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using LibraryManagement.DataAccessLayer;
using System.Threading.Tasks;

namespace LibraryManagement.BusnissLayer
{
    class BusinessClass
    {
        operationOnBooks Category = new operationOnBooks();
        public DataTable GetAllCategories()
        {
            Category.OrderCategories();
            return Category.GetAllCategories();
        }

        public bool AddNewContact(int CategoryId, string CategoryName)
        {
            int ID;

            ID = Category.AddNewContact(CategoryId, CategoryName);

            return (ID != -1);
        }

        public bool UpdateContact(int ID, string CategoryName)
        {
            return Category.UpdateContact(ID, CategoryName);
        }

        public bool DeleteContact(int ID)
        {
            return Category.DeleteContact(ID);
        }

        public DataTable SearchCategories(string Category_Name)
        {
            return Category.SearchCategories(Category_Name);
        }

        public bool isIDFound(int ID)
        {
            return Category.IsCategoryIDExist(ID);
        }

        public bool AddNewBooks(int IDBooks, string Title, string Author, string Categories, string Price, string Date, int Rate, string Cover)
        {
            int ID;

            ID = Category.AddNewBooks(IDBooks, Title, Author, Categories, Price, Date, Rate, Cover);

            return (ID != -1);
        }

        public DataTable GetAllBooks()
        {
            Category.OrderBooks();
            return Category.GetAllBooks();
        }


        public bool IsBooksIDExist(int ID)
        {
            return Category.IsBooksIDExist(ID);
        }

        public DataTable GetAllBooksCategory()
        {
            return Category.GetAllBooksCategory();
        }

        public bool UpdateBooks(int ID, string Title, string Author, string Category, string Price, string Date, int Rate, string Cover)
        {
            operationOnBooks book = new operationOnBooks();
            return book.UpdateBooks(ID, Title, Author, Category, Price, Date, Rate, Cover);
        }


        public bool DeleteBooks(int ID)
        {
            return Category.DeleteBooks(ID);
        }

        public DataTable GetAllCategoriesByID(int ID)
        {
            return Category.GetAllCategoriesByID(ID);
        }

        public DataTable SearchBooks(string Title)
        {
            return Category.SearchBooks(Title);
        }

        public DataTable GetAllStudents()
        {
            Category.OrderStudents();
            return Category.GetAllStudents();
        }

        public bool IsStudentIDExist(int ID)
        {
            return Category.IsStudentsIDExist(ID);
        }

        public bool AddNewStudents(int StudentID, string Name, string Location, string Phone, string Email, string School, string Dept, string Cover)
        {
            int ID;

            ID = Category.AddNewStudents(StudentID, Name, Location, Phone, Email, School, Dept, Cover);

            return (ID != -1);
        }

        public bool UpdateStudents(int ID, string Name, string Location, string Phone, string Email, string School, string Dept, string Cover)
        {
            return Category.UpdateStudents(ID, Name, Location, Phone, Email, School, Dept, Cover);
        }

        public bool DeleteStudents(int ID)
        {
            return Category.DeleteStudents(ID);
        }

        public DataTable SearchStudents(string Name)
        {
            return Category.SearchStudents(Name);
        }

        public DataTable GetAllBookSell()
        {
            Category.OrderBookSell();
            return Category.GetAllBookSell();
        }

        public DataTable GetAllIDAndNameForStudent()
        {
            Category.OrderStudents();
            return Category.GetAllIDAndNameForStudent();
        }

        public DataTable GetAllIDAndNameForBooks()
        {
            Category.OrderBooks();
            return Category.GetAllIDAndTitleForBooks();
        }

        public bool AddNewSell(int SellID, string StudentName, string BooksTitle, string Price, string BookDate)
        {
            int ID;

            ID = Category.AddNewSell(SellID, StudentName, BooksTitle, Price, BookDate);

            return (ID != -1);
        }

        public bool IsBookSellIDExist(int ID)
        {
            return Category.IsBookSellIDExist(ID);
        }


        public DataTable GetIDAndNameForStudent(string Name)
        {
            return Category.GetIDAndNameForStudent(Name);
        }

        public DataTable GetIDAndNameForBooks(string Title)
        {
            return Category.GetIDAndTitleForBooks(Title);
        }

        public bool UpdateBookSell(int ID, string StudentName, string BooksTitle, string Price, string BookDate)
        {
            return Category.UpdateBookSell(ID, StudentName, BooksTitle, Price, BookDate);
        }

        public bool DeleteBookSell(int ID)
        {
            return Category.DeleteBookSell(ID);
        }

        public DataTable SearchSeller(string Name)
        {
            return Category.SearchSeller(Name);
        }

        public DataTable SearchBooker(string Title)
        {
            return Category.SearchBooker(Title);
        }

        public DataTable SearchBookSell(string StudentBook)
        {
            return Category.SearchBookSell(StudentBook);
        }

        public DataTable GetAllBookBorrow()
        {
            Category.OrderBookBorrow();
            return Category.GetAllBookBorrow();
        }

        public bool IsBookBorrowIDExist(int ID)
        {
            return Category.IsBookBorrowIDExist(ID);
        }

        public bool AddNewBookBorrow(int BorrowID, string Name, string Title, string Date1, string Date2, string Price)
        {
            int ID;

            ID = Category.AddNewBookBorrow(BorrowID, Name, Title, Date1, Date2, Price);

            return (ID != -1);
        }

        public bool UpdateBookBorrow(int BorrowID, string Name, string Title, string Date1, string Date2, string Price)
        {
            return Category.UpdateBookBorrow(BorrowID, Name, Title, Date1, Date2, Price);
        }

        public bool DeleteBookBorrow(int ID)
        {
            return Category.DeleteBookBorrow(ID);
        }

        public DataTable SearchBookBorrow(string Name)
        {
            return Category.SearchBookBorrow(Name);
        }

        public DataTable GetAllUsers()
        {
            Category.OrderUsers();
            return Category.GetAllUsers();
        }

        public bool AddNewUser(int UserID, string FullName, string UserName, string PassWord, string TypeOfUser, int Permission)
        {
            int ID;

            ID = Category.AddNewUser(UserID, FullName, UserName, PassWord, TypeOfUser, Permission);

            return (ID != -1);
        }

        public bool UpdateUser(int ID, string FullName, string UserName, string PassWord, string TypeOfUser, int Permission)
        {
            return Category.UpdateUser(ID, FullName, UserName, PassWord, TypeOfUser, Permission);
        }

        public bool DeleteUSer(int ID)
        {
            return Category.DeleteUser(ID);
        }

        public bool IsUserIDExist(int ID)
        {
            return Category.IsUsersIDExist(ID);
        }

        public DataTable SearchUsers(string Name)
        {
            return Category.SearchUsers(Name);
        }

        public DataTable GetUserNameAndPassword(string UserName, string PassWord)
        {
            return Category.GetUserNameAndPassword(UserName, PassWord);
        }

        public DataTable CountOfBookSell()
        {
            return Category.CountOfBookSell();
        }

        public DataTable CountOfBookBorrow()
        {
            return Category.CountOfBookBorrow();
        }

        public DataTable CountOfBooks()
        {
            return Category.CountOfBooks();
        }

        public DataTable CountOfCategories()
        {
            return Category.CountOfCategories();
        }

        public DataTable CountOfStudents()
        {
            return Category.CountOfStudents();
        }

        public DataTable CountOfUsers()
        {
            return Category.CountOfUsers();
        }


    }
}
