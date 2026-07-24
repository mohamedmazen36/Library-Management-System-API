using BCrypt.Net;
using LibraryAPIDataAccessLayer;
using System.Data;
using static LibraryAPIDataAccessLayer.DataAccess;


namespace LibraryAPIBusinessLayer
{
    public class BusinessLayer
    {
        


        public class Members
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;
            public MemberDto MDto { get { return (new MemberDto(this.Id, this.FullName, this.Phone, this.Email, this.PasswordHash, this.Nationalid, this.Address, this.DateOfBirth, this.MembershipDate, this.IsActive)); } }


            public int Id { get; set; }
            public string FullName { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string PasswordHash { get; set; }
            public string Nationalid { get; set; }
            public string Address { get; set; }
            public DateTime DateOfBirth { get; set; }
            public DateTime MembershipDate { get; set; }
            public bool IsActive { get; set; }

            public Members(MemberDto memberDto, enMode cMode = enMode.AddNew)
            {
                this.Id = memberDto.Id;
                this.FullName = memberDto.FullName;
                this.Phone = memberDto.Phone;
                this.Email = memberDto.Email;
                this.PasswordHash = memberDto.PasswordHash;
                this.Nationalid = memberDto.Nationalid;
                this.Address = memberDto.Address;
                this.DateOfBirth = memberDto.DateOfBirth;
                this.MembershipDate = memberDto.MembershipDate;
                this.IsActive = memberDto.IsActive;

                this.Mode = cMode;

            }
            public static Members Find(int ID)
            {

                MemberDto MDTO = DataAccess.Members.GetMemberById(ID);

                if (MDTO != null)
                //we return new object of that student with the right data
                {

                    return new Members(MDTO, enMode.Update);
                }
                else
                    return null;
            }

            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewStudent())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateMembers();

                }

                return false;
            }
            private bool _AddNewStudent()
            {
                //call DataAccess Layer 
                //   SDTO.PasswordHash = BCrypt.Net.BCrypt.HashPassword(SDTO.PasswordHash);
                this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                this.Id = DataAccess.Members.AddMembers(MDto);

                return (this.Id != -1);
            }

            private bool _UpdateMembers()
            {
                //if (!this.PasswordHash.StartsWith("$2"))
                //{
                //    this.PasswordHash =
                //        BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //}

                //return StudentData.UpdateStudent(SDTO);
                //  this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);

                return DataAccess.Members.UpdateMembers(MDto);
            }

            public static bool DeleteStudent(int ID)
            {
                return DataAccess.Members.DeleteStudent(ID);
            }
            public static List<MemberDto> GetAllMembers()
            {
                return DataAccess.Members.GetAllMembers();
            }




        }
        public class Employees
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;
            public EmployeeDto EDto { get { return (new EmployeeDto(this.Id, this.FullName, this.Phone, this.Email, this.PasswordHash, this.JobTitle, this.HireDate, this.IsActive)); } }


            public int Id { get; set; }
            public string FullName { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string PasswordHash { get; set; }
            public string JobTitle { get; set; }
            public DateTime HireDate { get; set; }
            public bool IsActive { get; set; }

            public Employees(EmployeeDto employeeDto, enMode cMode = enMode.AddNew)
            {
                this.Id = employeeDto.Id;
                this.FullName = employeeDto.FullName;
                this.Phone = employeeDto.Phone;
                this.Email = employeeDto.Email;
                this.PasswordHash = employeeDto.PasswordHash;
                this.JobTitle = employeeDto.JobTitle;
                this.HireDate = employeeDto.HireDate;
                this.IsActive = employeeDto.IsActive;

                this.Mode = cMode;

            }
            public static List<EmployeeDto> GetAllEmployees()
            {
                return DataAccess.Employees.GetAllEmployees();
            }
            public static Employees Find(int ID)
            {

                EmployeeDto EDto = DataAccess.Employees.GetEmployeeById(ID);

                if (EDto != null)
                //we return new object of that student with the right data
                {

                    return new Employees(EDto, enMode.Update);
                }
                else
                    return null;
            }
            private bool _AddNewEmployee()
            {
                //call DataAccess Layer 
                //   SDTO.PasswordHash = BCrypt.Net.BCrypt.HashPassword(SDTO.PasswordHash);
                this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                this.Id = DataAccess.Employees.AddEmployees(EDto);

                return (this.Id != -1);
            }

            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewEmployee())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateEmployees();

                }

                return false;
            }



            private bool _UpdateEmployees()
            {
                //if (!this.PasswordHash.StartsWith("$2"))
                //{
                //    this.PasswordHash =
                //        BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //}

                //return StudentData.UpdateStudent(SDTO);
                //  this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);

                return DataAccess.Employees.UpdateEmployees(EDto);
            }

            public static bool DeleteEmployee(int ID)
            {
                return DataAccess.Employees.DeleteEmployee(ID);
            }


        }
        public class Categories
        {
            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;
            public CategoryDTO CDto { get { return (new CategoryDTO(this.Id, this.CategoryName, this.Description)); } }


            public int Id { get; set; }
            public string CategoryName { get; set; }
            public string Description { get; set; }


            public Categories(CategoryDTO categoryDto, enMode cMode = enMode.AddNew)
            {
                this.Id = categoryDto.CategoryID;
                this.CategoryName = categoryDto.CategoryName;
                this.Description = categoryDto.Description;
                this.Mode = cMode;
            }

            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewCategory())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateCategories();

                }

                return false;
            }



            private bool _UpdateCategories()
            {
                //if (!this.PasswordHash.StartsWith("$2"))
                //{
                //    this.PasswordHash =
                //        BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //}

                //return StudentData.UpdateStudent(SDTO);
                //  this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);

                return DataAccess.Categories.UpdateCategories(CDto);
            }



            public static List<CategoryDTO> GetAllCategories()
            {
                return DataAccess.Categories.GetAllCategories();
            }
            public static Categories Find(int ID)
            {

                CategoryDTO CDto = DataAccess.Categories.GetCategoryById(ID);

                if (CDto != null)
                //we return new object of that student with the right data
                {

                    return new Categories(CDto, enMode.Update);
                }
                else
                    return null;
            }
            private bool _AddNewCategory()
            {
                //call DataAccess Layer 
                //   SDTO.PasswordHash = BCrypt.Net.BCrypt.HashPassword(SDTO.PasswordHash);
                // this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                this.Id = DataAccess.Categories.AddCategory(CDto);

                return (this.Id != -1);
            }

            public static bool DeleteCategory(int ID)
            {
                return DataAccess.Categories.DeleteCategory(ID);
            }
        }
        public class Authors
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;
            public AuthorDto ADto { get { return (new AuthorDto(this.Id, this.FullName, this.BirthDate, this.Country, this.Biography)); } }


            public int Id { get; set; }
            public string FullName { get; set; }
            public DateTime BirthDate { get; set; }

            public string Country { get; set; }

            public string Biography { get; set; }

            public Authors(AuthorDto authordto, enMode cMode = enMode.AddNew)
            {
                this.Id = authordto.Id;
                this.FullName = authordto.FullName;
                this.BirthDate = authordto.BirthDate;
                this.Country = authordto.Country;
                this.Biography = authordto.Biography;
                this.Mode = cMode;
            }
            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewAuthor())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateAuthors();

                }

                return false;
            }



            private bool _UpdateAuthors()
            {
                //if (!this.PasswordHash.StartsWith("$2"))
                //{
                //    this.PasswordHash =
                //        BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //}

                //return StudentData.UpdateStudent(SDTO);
                //  this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);

                return DataAccess.Authors.UpdateAuthors(ADto);
            }

            public static Authors Find(int ID)
            {

                AuthorDto ADto = DataAccess.Authors.GetAuthorById(ID);

                if (ADto != null)
                //we return new object of that student with the right data
                {

                    return new Authors(ADto, enMode.Update);
                }
                else
                    return null;
            }

            public static List<AuthorDto> GetAllAuthors()
            {
                return DataAccess.Authors.GetAllAuthors();
            }


            private bool _AddNewAuthor()
            {
                //call DataAccess Layer 
                //   SDTO.PasswordHash = BCrypt.Net.BCrypt.HashPassword(SDTO.PasswordHash);
                // this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                this.Id = DataAccess.Authors.AddAuthors(ADto);

                return (this.Id != -1);
            }



            public static bool DeleteAuthors(int ID)
            {
                return DataAccess.Authors.DeleteAuthors(ID);
            }





        }
        public class Publishers
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;
            public PublisherDto PDto { get { return (new PublisherDto(this.Id, this.Name, this.Phone, this.Email , Address)); } }


            public int Id { get; set; }
            public string Name { get; set; }

            public string Phone { get; set; }

            public string Email { get; set; }

           
            public string Address { get; set; }


            public Publishers(PublisherDto publisherdto, enMode cMode = enMode.AddNew)
            {
                this.Id = publisherdto.Id;
                this.Name = publisherdto.Name;
                this.Phone = publisherdto.Phone;
                this.Email = publisherdto.Email;
      
                this.Address = publisherdto.Address;
                this.Mode = cMode;
            }
            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewPublishers())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdatePublishers();

                }

                return false;
            }



            private bool _UpdatePublishers()
            {
                //if (!this.PasswordHash.StartsWith("$2"))
                //{
                //    this.PasswordHash =
                //        BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //}

                //return StudentData.UpdateStudent(SDTO);
                //  this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);

                return DataAccess.Publishers.UpdatePublishers(PDto);
            }

            public static Publishers Find(int ID)
            {

                PublisherDto PDto = DataAccess.Publishers.GetPublisherById(ID);

                if (PDto != null)
                //we return new object of that student with the right data
                {

                    return new Publishers(PDto, enMode.Update);
                }
                else
                    return null;
            }

            public static List<PublisherDto> GetAllPublishers()
            {
                return DataAccess.Publishers.GetAllPublishers();
            }


            private bool _AddNewPublishers()
            {
                //call DataAccess Layer 
                //   SDTO.PasswordHash = BCrypt.Net.BCrypt.HashPassword(SDTO.PasswordHash);
                // this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                this.Id = DataAccess.Publishers.AddPublishers(PDto);

                return (this.Id != -1);
            }



            public static bool DeletePublishers(int ID)
            {
                return DataAccess.Publishers.DeletePublishers(ID);
            }





        }
        public class Books
        {



            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;
            public BookDto BDto { get { return (new BookDto(this.Id, this.Title, this.ISBN, this.PublicationYear, this.Edition, this.Language, this.Pages, this.Description, this.CategoryId, this.PublisherId)); } }


            public int Id { get; set; }
            public string Title { get; set; }

            public string ISBN { get; set; }

            public short? PublicationYear { get; set; }
            public string Edition { get; set; }
            public string Language { get; set; }

            public short? Pages { get; set; }
            public string Description { get; set; }
            public int CategoryId { get; set; }
            public int PublisherId { get; set; }


            public Books(BookDto bookdto, enMode cMode = enMode.AddNew)
            {
                this.Id = bookdto.Id;
                this.Title = bookdto.Title;
                this.ISBN = bookdto.ISBN;
                this.PublicationYear = bookdto.PublicationYear;
                this.Edition = bookdto.Edition;
                this.Language = bookdto.Language;
                this.Pages = bookdto.Pages;
                this.Description = bookdto.Description;
                this.CategoryId = bookdto.CategoryId;
                this.CategoryId = bookdto.CategoryId;
                this.PublisherId = bookdto.PublisherId;

                this.Mode = cMode;
            }
            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewBooks())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateBooks();

                }

                return false;
            }



            private bool _UpdateBooks()
            {
                //if (!this.PasswordHash.StartsWith("$2"))
                //{
                //    this.PasswordHash =
                //        BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //}

                //return StudentData.UpdateStudent(SDTO);
                //  this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);

                return DataAccess.Books.UpdateBooks(BDto);
            }

            public static Books Find(int ID)
            {

                BookDto BDto = DataAccess.Books.GetBookById(ID);

                if (BDto != null)
                //we return new object of that student with the right data
                {

                    return new Books(BDto, enMode.Update);
                }
                else
                    return null;
            }

            public static List<BookDto> GetAllBooks()
            {
                return DataAccess.Books.GetAllBooks();
            }


            private bool _AddNewBooks()
            {
                //call DataAccess Layer 
                //   SDTO.PasswordHash = BCrypt.Net.BCrypt.HashPassword(SDTO.PasswordHash);
                // this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                this.Id = DataAccess.Books.AddBooks(BDto);

                return (this.Id != -1);
            }



            public static bool DeleteBooks(int ID)
            {
                return DataAccess.Books.DeleteBooks(ID);
            }





        }
        public class BookCopies
        {



            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;
            public BookCopyDto BCDto { get { return (new BookCopyDto(this.CopyID, this.BookID, this.Barcode, this.ShelfNumber, this.Status, this.CreatedAt)); } }


            public int CopyID { get; set; }
            public int BookID { get; set; }
            public string Barcode { get; set; } = string.Empty;
            public string? ShelfNumber { get; set; }
            public string Status { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }



            public BookCopies(BookCopyDto bookcopydto, enMode cMode = enMode.AddNew)
            {
                this.CopyID = bookcopydto.CopyID;
                this.BookID = bookcopydto.BookID;
                this.Barcode = bookcopydto.Barcode;
                this.ShelfNumber = bookcopydto.ShelfNumber;
                this.Status = bookcopydto.Status;
                this.CreatedAt = bookcopydto.CreatedAt;

                this.Mode = cMode;


            }
            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewBookCopies())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateBookCopies();

                }

                return false;
            }



            private bool _UpdateBookCopies()
            {
                //if (!this.PasswordHash.StartsWith("$2"))
                //{
                //    this.PasswordHash =
                //        BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //}

                //return StudentData.UpdateStudent(SDTO);
                //  this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                //this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);

                return DataAccess.BookCopies.UpdateBookCopies(BCDto);
            }

            public static BookCopies Find(int ID)
            {

                BookCopyDto BCDto = DataAccess.BookCopies.GetBookCopyById(ID);

                if (BCDto != null)
                //we return new object of that student with the right data
                {

                    return new BookCopies(BCDto, enMode.Update);
                }
                else
                    return null;
            }

            public static List<BookCopyDto> GetAllBookCopies()
            {
                return DataAccess.BookCopies.GetAllBookCopies();
            }


            private bool _AddNewBookCopies()
            {
                //call DataAccess Layer 
                //   SDTO.PasswordHash = BCrypt.Net.BCrypt.HashPassword(SDTO.PasswordHash);
                // this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(this.PasswordHash);
                this.CopyID = DataAccess.BookCopies.AddBookCopies(BCDto);

                return (this.CopyID != -1);
            }



            public static bool DeleteBookCopies(int ID)
            {
                return DataAccess.BookCopies.DeleteBookCopy(ID);
            }




        }
        public class BooksAuthors
        {
            public enum enMode
            {
                AddNew = 0,
                Update = 1
            }

            public enMode Mode = enMode.AddNew;

            public int BookID { get; set; }
            public int AuthorID { get; set; }

            public BookAuthorDto BADto
            {
                get
                {
                    return new BookAuthorDto(BookID, AuthorID);
                }
            }

            public BooksAuthors(BookAuthorDto bookAuthorDto, enMode cMode = enMode.AddNew)
            {
                BookID = bookAuthorDto.BookID;
                AuthorID = bookAuthorDto.AuthorID;
                Mode = cMode;
            }
            private bool _AddNewBookAuthor()
            {
                return DataAccess.BookAuthors.AddBookAuthor(BADto);
            }

            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:

                        if (_AddNewBookAuthor())
                        {
                            Mode = enMode.Update;
                            return true;
                        }

                        return false;

                    case enMode.Update:

                        return UpdateBookAuthor(BookID, AuthorID, BADto);
                }

                return false;
            }
           

            public static List<BookAuthorDto> GetAllBookAuthors()
            {
                return DataAccess.BookAuthors.GetAllBookAuthors();
            }

            public static BookAuthorDto GetBookAuthorById(int bookId, int authorId)
            {
                return DataAccess.BookAuthors.GetBookAuthorById(bookId, authorId);
            }

            public static bool UpdateBookAuthor(int oldBookId, int oldAuthorId, BookAuthorDto bookAuthorDto)
            {
                return DataAccess.BookAuthors.UpdateBookAuthor(oldBookId, oldAuthorId, bookAuthorDto);
            }

            public static bool DeleteBookAuthor(int bookId, int authorId)
            {
                return DataAccess.BookAuthors.DeleteBookAuthor(bookId, authorId);
            }
        }
        public class Borrowing
        {
            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public BorrowingDto BDto
            {
                get
                {
                    return new BorrowingDto(
                        this.BorrowingID,
                        this.MemberID,
                        this.CopyID,
                        this.EmployeeID,
                        this.BorrowDate,
                        this.DueDate,
                        this.ReturnDate,
                        this.Status
                    );
                }
            }

            public int BorrowingID { get; set; }

            public int MemberID { get; set; }

            public int CopyID { get; set; }

            public int EmployeeID { get; set; }

            public DateTime BorrowDate { get; set; }

            public DateTime DueDate { get; set; }

            public DateTime? ReturnDate { get; set; }

            public string Status { get; set; }

            public Borrowing()
            {
                BorrowingID = -1;
                MemberID = -1;
                CopyID = -1;
                EmployeeID = -1;
                BorrowDate = DateTime.Now;
                DueDate = DateTime.Now;
                ReturnDate = null;
                Status = "";

                Mode = enMode.AddNew;
            }

            public Borrowing(BorrowingDto dto)
            {
                BorrowingID = dto.BorrowingID;
                MemberID = dto.MemberID;
                CopyID = dto.CopyID;
                EmployeeID = dto.EmployeeID;
                BorrowDate = dto.BorrowDate;
                DueDate = dto.DueDate;
                ReturnDate = dto.ReturnDate;
                Status = dto.Status;

                Mode = enMode.Update;
            }



            private bool _AddNewBorrowing()
            {
                this.BorrowingID = DataAccess.Borrowings.BorrowBook(this.BDto);

                return (this.BorrowingID != -1);
            }

            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:

                        if (_AddNewBorrowing())
                        {
                            Mode = enMode.Update;
                            return true;
                        }

                        return false;

                    default:
                        return false;
                }
            }

            public static bool ReturnBook(int BorrowingID)
            {
                return LibraryAPIDataAccessLayer.DataAccess.Borrowings.ReturnBook(BorrowingID);
            }


            public static List<BorrowingDto> GetAllBorrowings()
            {
                return LibraryAPIDataAccessLayer.DataAccess.Borrowings.GetAllBorrowings();
            }

            public static Borrowing Find(int BorrowingID)
            {
                BorrowingDto dto = LibraryAPIDataAccessLayer.DataAccess.Borrowings.GetBorrowingById(BorrowingID);

                if (dto != null)
                    return new Borrowing(dto);

                return null;
            }

            public static List<BorrowingDto> GetBorrowingsByMember(int MemberID)
            {
                return LibraryAPIDataAccessLayer.DataAccess.Borrowings.GetBorrowingsByMember(MemberID);
            }

            public static List<BorrowingDto> GetActiveBorrowings()
            {
                return LibraryAPIDataAccessLayer.DataAccess.Borrowings.GetActiveBorrowings();
            }

            public static bool DeleteBorrowing(int id)
            {
                return DataAccess.Borrowings.DeleteBorrowing(id);
            }

        }
        public class Reservation
        {
            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public ReservationDto RDto
            {
                get
                {
                    return new ReservationDto(
                        this.ReservationID,
                        this.MemberID,
                        this.BookID,
                        this.ReservationDate,
                        this.ExpirationDate,
                        this.Status
                    );
                }
            }

            public int ReservationID { get; set; }

            public int MemberID { get; set; }

            public int BookID { get; set; }

            public DateTime ReservationDate { get; set; }

            public DateTime ExpirationDate { get; set; }

            public string Status { get; set; }

            public Reservation()
            {
                ReservationID = -1;
                MemberID = -1;
                BookID = -1;
                ReservationDate = DateTime.Now;
                ExpirationDate = DateTime.Now;
                Status = "";

                Mode = enMode.AddNew;
            }

            public Reservation(ReservationDto dto)
            {
                this.ReservationID = dto.ReservationID;
                this.MemberID = dto.MemberID;
                this.BookID = dto.BookID;
                this.ReservationDate = dto.ReservationDate;
                this.ExpirationDate = dto.ExpirationDate;
                this.Status = dto.Status;

                Mode = enMode.Update;
            }


            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:

                        if (_ReserveBook())
                        {
                            Mode = enMode.Update;
                            return true;
                        }

                        return false;

                    default:
                        return false;
                }
            }

            private bool _ReserveBook()
            {
                this.ReservationID = LibraryAPIDataAccessLayer.DataAccess.Reservations.ReserveBook(this.RDto);

                return (this.ReservationID != -1);
            }

            public static bool CancelReservation(int ReservationID)
            {
                return LibraryAPIDataAccessLayer.DataAccess.Reservations.CancelReservation(ReservationID);
            }

            public static List<ReservationDto> GetAllReservations()
            {
                return LibraryAPIDataAccessLayer.DataAccess.Reservations.GetAllReservations();
            }

            public static Reservation Find(int ReservationID)
            {
                ReservationDto dto = LibraryAPIDataAccessLayer.DataAccess.Reservations.GetReservationById(ReservationID);

                if (dto != null)
                    return new Reservation(dto);

                return null;
            }

            public static List<ReservationDto> GetReservationsByMember(int MemberID)
            {
                return LibraryAPIDataAccessLayer.DataAccess.Reservations.GetReservationsByMember(MemberID);
            }

            public static List<ReservationDto> GetActiveReservations()
            {
                return LibraryAPIDataAccessLayer.DataAccess.Reservations.GetActiveReservations();
            }

            public static bool DeleteReservation(int reservationID)
            {
                return DataAccess.Reservations.DeleteReservation(reservationID);
            }

        }
        public class Fine
        {
            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public FineDto FDto
            {
                get
                {
                    return new FineDto(
                        this.FineID,
                        this.BorrowingID,
                        this.LateDays,
                        this.Amount,
                        this.IsPaid,
                        this.PaymentDate
                    );
                }
            }

            public int FineID { get; set; }

            public int BorrowingID { get; set; }

            public short LateDays { get; set; }

            public decimal Amount { get; set; }

            public bool IsPaid { get; set; }

            public DateTime? PaymentDate { get; set; }

            public Fine()
            {
                FineID = -1;
                BorrowingID = -1;
                LateDays = 0;
                Amount = 0;
                IsPaid = false;
                PaymentDate = null;

                Mode = enMode.AddNew;
            }

            public Fine(FineDto dto)
            {
                this.FineID = dto.FineID;
                this.BorrowingID = dto.BorrowingID;
                this.LateDays = dto.LateDays;
                this.Amount = dto.Amount;
                this.IsPaid = dto.IsPaid;
                this.PaymentDate = dto.PaymentDate;

                Mode = enMode.Update;
            }

            private bool _AddNewFine()
            {
                this.FineID = LibraryAPIDataAccessLayer.DataAccess.Fines.AddNewFine(this.FDto);

                return (this.FineID != -1);
            }
            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:

                        if (_AddNewFine())
                        {
                            Mode = enMode.Update;
                            return true;
                        }

                        return false;

                    case enMode.Update:

                        return _UpdateFine();
                }

                return false;
            }
            //public bool Save()
            //{
            //    switch (Mode)
            //    {
            //        case enMode.AddNew:

            //            if (_AddNewFine())
            //            {
            //                Mode = enMode.Update;
            //                return true;
            //            }

            //            return false;

            //        default:
            //            return false;
            //    }
            //}

            private bool _UpdateFine()
            {
                return LibraryAPIDataAccessLayer.DataAccess.Fines.UpdateFine(this.FDto);
            }


            public static List<FineDto> GetAllFines()
            {
                return LibraryAPIDataAccessLayer.DataAccess.Fines.GetAllFines();
            }
            public static Fine Find(int FineID)
            {
                FineDto dto = LibraryAPIDataAccessLayer.DataAccess.Fines.GetFineById(FineID);

                if (dto != null)
                    return new Fine(dto);

                return null;
            }

            public static bool DeleteFine(int FineID)
            {
                return LibraryAPIDataAccessLayer.DataAccess.Fines.DeleteFine(FineID);
            }
        }
        public class Setting
        {
            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public SettingDto SDto
            {
                get
                {
                    return new SettingDto(
                        this.SettingID,
                        this.DefaultBorrowDays,
                        this.FinePerDay,
                        this.MaxBorrowBooks
                    );
                }
            }

            public int SettingID { get; set; }

            public byte DefaultBorrowDays { get; set; }

            public decimal FinePerDay { get; set; }

            public byte MaxBorrowBooks { get; set; }

            public Setting()
            {
                this.SettingID = -1;
                this.DefaultBorrowDays = 0;
                this.FinePerDay = 0;
                this.MaxBorrowBooks = 0;

                Mode = enMode.AddNew;
            }

            public Setting(SettingDto dto)
            {
                this.SettingID = dto.SettingID;
                this.DefaultBorrowDays = dto.DefaultBorrowDays;
                this.FinePerDay = dto.FinePerDay;
                this.MaxBorrowBooks = dto.MaxBorrowBooks;

                Mode = enMode.Update;
            }

            private bool _AddNewSetting()
            {
                this.SettingID = LibraryAPIDataAccessLayer.DataAccess.Settings.AddSetting(this.SDto);

                return (this.SettingID != -1);
            }


            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:

                        if (_AddNewSetting())
                        {
                            Mode = enMode.Update;
                            return true;
                        }

                        return false;

                    case enMode.Update:

                        return _UpdateSetting();
                }

                return false;
            }
            private bool _UpdateSetting()
            {
                return LibraryAPIDataAccessLayer.DataAccess.Settings.UpdateSetting(this.SDto);
            }


            public static List<SettingDto> GetAllSettings()
            {
                return LibraryAPIDataAccessLayer.DataAccess.Settings.GetAllSettings();
            }

            public static Setting Find(int SettingID)
            {
                SettingDto dto = LibraryAPIDataAccessLayer.DataAccess.Settings.GetSettingById(SettingID);

                if (dto != null)
                    return new Setting(dto);

                return null;
            }
            public static bool DeleteSetting(int SettingID)
            {
                return LibraryAPIDataAccessLayer.DataAccess.Settings.DeleteSetting(SettingID);
            }

        }


    }


    



}
