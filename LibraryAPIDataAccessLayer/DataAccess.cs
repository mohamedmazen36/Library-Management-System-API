using System;
using System.Data;
using Microsoft.Data.SqlClient;


namespace LibraryAPIDataAccessLayer
{
    public class MemberDto
    {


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

        public MemberDto()
        {


        }

        public MemberDto(int id , string fullname ,string phone , string email , string password , string nationalid , string address , DateTime dateOfbirth , DateTime membershipdate ,bool isactive)
        {


            this.Id = id;
            this.FullName= fullname;
            this.Phone = phone;
            this.Email = email;
            this.PasswordHash = password;
            this.Nationalid = nationalid;
            this.Address = address;
            this.DateOfBirth = dateOfbirth;
            this.MembershipDate = membershipdate;
            this.IsActive = isactive;


        }


    }
    public class EmployeeDto
    {

        public int Id { get; set; }
        public string FullName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string JobTitle { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }


        public EmployeeDto()
        {


        }


        public EmployeeDto( int id , string fullname , string phone , string email , string passwordhash , string jobtitle , DateTime hiredate , bool isactive)
        {
            this.Id = id;
            this.FullName = fullname;
            this.Phone = phone;
            this.Email = email;
            this.PasswordHash = passwordhash;
            this.JobTitle = jobtitle;
            this.HireDate = hiredate;
            this.IsActive = isactive;
        }





    }
    public class CategoryDTO
    {
        public int CategoryID { get; set; }

        public string CategoryName { get; set; }

        public string? Description { get; set; }

        public CategoryDTO()
        {

        }

        public CategoryDTO(int categoryID, string categoryName, string? description)
        {
           this.CategoryID = categoryID;
           this.CategoryName = categoryName;
           this.Description = description;
        }
    }
    public class AuthorDto
    {

        public int Id { get; set; }
        public string FullName { get; set; }

        public DateTime BirthDate { get; set; }
        public string Country { get; set; }
        public string Biography { get; set; }


        public AuthorDto()
        {




        }

        public AuthorDto(int id, string fullname, DateTime bithdate, string country, string biography)
        {

            this.Id = id;
            this.FullName = fullname;
            this.BirthDate = bithdate;
            this.Country = country;
            this.Biography = biography;


        }

    }
    public class PublisherDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
   

        public string Address { get; set; }


        public PublisherDto()
        {



        }
        public PublisherDto(int id , string name , string phone , string email , string address)
        {

            this.Id = id;
            this.Name = name;
            this.Phone = phone;
            this.Email = email;
        
            this.Address = address;

        }

    }
    public class BookDto
    {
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

        public BookDto()
        {



        }
        public BookDto(int id, string title,string isbn, short? publicationYear, string edition, string language , short? pages ,string description,int categoryid , int publisherid)
        {

            this.Id = id;
            this.Title = title;
            this.ISBN = isbn;
            this.PublicationYear = publicationYear;
            this.Edition = edition;
            this.Language = language;
            this.Pages = pages;
            this.Description = description;
            this.CategoryId = categoryid;
            this.PublisherId = publisherid;
        }

    }
    public class BookCopyDto
    {
        public int CopyID { get; set; }
        public int BookID { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string? ShelfNumber { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public BookCopyDto()
        {


        }

        public BookCopyDto(int copyID, int bookID, string barcode,
            string? shelfNumber, string status, DateTime createdAt)
        {
            CopyID = copyID;
            BookID = bookID;
            Barcode = barcode;
            ShelfNumber = shelfNumber;
            Status = status;
            CreatedAt = createdAt;
        }
    }
    public class BookAuthorDto
    {
        public int BookID { get; set; }
        public int AuthorID { get; set; }

        public BookAuthorDto()
        {

        }

        public BookAuthorDto(int bookID, int authorID)
        {
            BookID = bookID;
            AuthorID = authorID;
        }
    }
    public class BorrowingDto
    {
        public int BorrowingID { get; set; }

        public int MemberID { get; set; }

        public int CopyID { get; set; }

        public int EmployeeID { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public string Status { get; set; }

        public BorrowingDto()
        {

        }

        public BorrowingDto(
            int borrowingID,
            int memberID,
            int copyID,
            int employeeID,
            DateTime borrowDate,
            DateTime dueDate,
            DateTime? returnDate,
            string status)
        {
            this.BorrowingID = borrowingID;
            this. MemberID = memberID;
            this.CopyID = copyID;
            this.EmployeeID = employeeID;
            this.BorrowDate = borrowDate;
            this.DueDate = dueDate;
            this.ReturnDate = returnDate;
            this.Status = status;
        }
    }
    public class ReservationDto
    {
        public int ReservationID { get; set; }

        public int MemberID { get; set; }

        public int BookID { get; set; }

        public DateTime ReservationDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public string Status { get; set; }

        public ReservationDto()
        {

        }

        public ReservationDto(
            int reservationID,
            int memberID,
            int bookID,
            DateTime reservationDate,
            DateTime expirationDate,
            string status)
        {
            this.ReservationID = reservationID;
            this.MemberID = memberID;
            this.BookID = bookID;
            this.ReservationDate = reservationDate;
            this.ExpirationDate = expirationDate;
            this.Status = status;
        }
    }
    public class FineDto
    {
        public int FineID { get; set; }

        public int BorrowingID { get; set; }

        public short LateDays { get; set; }

        public decimal Amount { get; set; }

        public bool IsPaid { get; set; }

        public DateTime? PaymentDate { get; set; }

        public FineDto()
        {

        }

        public FineDto(
            int fineID,
            int borrowingID,
            short lateDays,
            decimal amount,
            bool isPaid,
            DateTime? paymentDate)
        {
            this.FineID = fineID;
            this.BorrowingID = borrowingID;
            this.LateDays = lateDays;
            this.Amount = amount;
            this.IsPaid = isPaid;
            this.PaymentDate = paymentDate;
        }
    }
    public class SettingDto
    {
        public int SettingID { get; set; }

        public byte DefaultBorrowDays { get; set; }

        public decimal FinePerDay { get; set; }

        public byte MaxBorrowBooks { get; set; }

        public SettingDto()
        {

        }

        public SettingDto(
            int settingID,
            byte defaultBorrowDays,
            decimal finePerDay,
            byte maxBorrowBooks)
        {
            this.SettingID = settingID;
            this.DefaultBorrowDays = defaultBorrowDays;
            this.FinePerDay = finePerDay;
            this.MaxBorrowBooks = maxBorrowBooks;
        }
    }
    public class DataAccess
    {
        static string _ConnectionString =
                "Server=.;Database=LibraryDB;User Id=sa;Password=123456;TrustServerCertificate=True;";


        public class Members
        {
            public static List<MemberDto> GetAllMembers()
            {
                var MemberList = new List<MemberDto>();
                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetAllMembers", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Connection.Open();


                        using (SqlDataReader reader = Command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                MemberList.Add(new MemberDto
                                (
                                    reader.GetInt32(reader.GetOrdinal("MemberID")),
                                    reader.GetString(reader.GetOrdinal("FullName")),
                                    reader.GetString(reader.GetOrdinal("Phone")),
                                    reader.GetString(reader.GetOrdinal("Email")),
                                    reader.GetString(reader.GetOrdinal("PasswordHash")),
                                    reader.GetString(reader.GetOrdinal("Nationalid")),
                                    reader.GetString(reader.GetOrdinal("Address")),
                                    reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                                    reader.GetDateTime(reader.GetOrdinal("MembershipDate")),
                                    reader.GetBoolean(reader.GetOrdinal("IsActive"))


                                ));
                            }
                        }


                    }
                    return MemberList;

                }


            }
            public static MemberDto GetMemberById(int MemberId)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("SP_GetMemberById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@MemberId", MemberId);

                    Connection.Open();
                    using (var reader = Command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new MemberDto
                            (
                                


                                    reader.GetInt32(reader.GetOrdinal("MemberID")),
                                    reader.GetString(reader.GetOrdinal("FullName")),
                                    reader.GetString(reader.GetOrdinal("Phone")),
                                    reader.GetString(reader.GetOrdinal("Email")),
                                    reader.GetString(reader.GetOrdinal("PasswordHash")),
                                    reader.GetString(reader.GetOrdinal("Nationalid")),
                                    reader.GetString(reader.GetOrdinal("Address")),
                                    reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                                    reader.GetDateTime(reader.GetOrdinal("MembershipDate")),
                                    reader.GetBoolean(reader.GetOrdinal("IsActive"))
                            );
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }

            public static int AddMembers (MemberDto memberDto)
            {

                using ( var Connection = new SqlConnection(_ConnectionString))
                {
                    using (var Command = new SqlCommand("SP_AddNewMembers", Connection))
                    {

                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@FullName", memberDto.FullName);
                        Command.Parameters.AddWithValue("@Phone", memberDto.Phone);
                        Command.Parameters.AddWithValue("@Email", memberDto.Email);
                        Command.Parameters.AddWithValue("@PasswordHash", memberDto.PasswordHash);
                        Command.Parameters.AddWithValue("@Nationalid", memberDto.Nationalid);
                        Command.Parameters.AddWithValue("@Address", memberDto.Address);
                        Command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = memberDto.DateOfBirth;
                        Command.Parameters.Add("@Membershipdate", SqlDbType.Date).Value = memberDto.MembershipDate;
                        //Command.Parameters.AddWithValue("@DateOfBirth", memberDto.DateOfBirth);
                        //Command.Parameters.AddWithValue("@Membershipdate", memberDto.MemberhipDate);
                        Command.Parameters.AddWithValue("@IsActive", memberDto.IsActive);

                        var outputIdParam = new SqlParameter("@NewMemberId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(outputIdParam);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        return (int)outputIdParam.Value;


                    }


                }


            }

            public static bool UpdateMembers(MemberDto memberDto)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("SP_UpdateMembers", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Memberid", memberDto.Id);
                    Command.Parameters.AddWithValue("@FullName", memberDto.FullName);
                    Command.Parameters.AddWithValue("@Phone", memberDto.Phone);
                    Command.Parameters.AddWithValue("@Email", memberDto.Email);
                    Command.Parameters.AddWithValue("@PasswordHash", memberDto.PasswordHash);
                    Command.Parameters.AddWithValue("@Nationalid", memberDto.Nationalid);
                    Command.Parameters.AddWithValue("@Address", memberDto.Address);
                    Command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = memberDto.DateOfBirth;
                    Command.Parameters.Add("@MembershipDate", SqlDbType.Date).Value = memberDto.MembershipDate;
                    Command.Parameters.AddWithValue("@IsActive", memberDto.IsActive);
                    Connection.Open();
                    Command.ExecuteNonQuery();
                    return true;

                }
            }


            public static bool DeleteStudent(int memberId)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("SP_DeleteMember", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@MemberId", memberId);

                    Connection.Open();

                    int rowsAffected = (int)Command.ExecuteScalar();
                    return (rowsAffected == 1);


                }
            }

        }
        public class Employees
        {
            public static List<EmployeeDto> GetAllEmployees()
            {
                var EmployeeList = new List<EmployeeDto>();
                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("sp_Employees_GetAllEmployees", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Connection.Open();


                        using (SqlDataReader reader = Command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                EmployeeList.Add(new EmployeeDto
                                (
                                    reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                                    reader.GetString(reader.GetOrdinal("FullName")),
                                    reader.GetString(reader.GetOrdinal("Phone")),
                                    reader.GetString(reader.GetOrdinal("Email")),
                                    reader.GetString(reader.GetOrdinal("PasswordHash")),
                                    reader.GetString(reader.GetOrdinal("JobTitle")),
                                    reader.GetDateTime(reader.GetOrdinal("HireDate")),
                                    reader.GetBoolean(reader.GetOrdinal("IsActive"))


                                ));
                            }
                        }


                    }
                    return EmployeeList;

                }


            }





            public static EmployeeDto GetEmployeeById(int MemberId)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Employees_GetEmployeeById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@EmployeeId", MemberId);

                    Connection.Open();
                    using (var reader = Command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new EmployeeDto
                            (



                                    reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                                    reader.GetString(reader.GetOrdinal("FullName")),
                                    reader.GetString(reader.GetOrdinal("Phone")),
                                    reader.GetString(reader.GetOrdinal("Email")),
                                    reader.GetString(reader.GetOrdinal("PasswordHash")),
                                    reader.GetString(reader.GetOrdinal("JobTitle")),
                                    reader.GetDateTime(reader.GetOrdinal("HireDate")),
                                    reader.GetBoolean(reader.GetOrdinal("IsActive"))
                            );
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }


            public static int AddEmployees(EmployeeDto employeedto)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                {
                    using (var Command = new SqlCommand("sp_Employees_AddNewEmployees", Connection))
                    {

                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@FullName", employeedto.FullName);
                        Command.Parameters.AddWithValue("@Phone", employeedto.Phone);
                        Command.Parameters.AddWithValue("@Email", employeedto.Email);
                        Command.Parameters.AddWithValue("@PasswordHash", employeedto.PasswordHash);
                        Command.Parameters.AddWithValue("@JobTitle", employeedto.JobTitle);
                        Command.Parameters.Add("@HireDate", SqlDbType.Date).Value = employeedto.HireDate;
     
                        //Command.Parameters.AddWithValue("@DateOfBirth", memberDto.DateOfBirth);
                        //Command.Parameters.AddWithValue("@Membershipdate", memberDto.MemberhipDate);
                        Command.Parameters.AddWithValue("@IsActive", employeedto.IsActive);

                        var outputIdParam = new SqlParameter("@NewEmployeeId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(outputIdParam);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        return (int)outputIdParam.Value;


                    }


                }


            }





            public static bool UpdateEmployees(EmployeeDto employeedto)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Employees_UpdateEmployees", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@EmployeeId", employeedto.Id);
                    Command.Parameters.AddWithValue("@FullName", employeedto.FullName);
                    Command.Parameters.AddWithValue("@Phone", employeedto.Phone);
                    Command.Parameters.AddWithValue("@Email", employeedto.Email);
                    Command.Parameters.AddWithValue("@PasswordHash", employeedto.PasswordHash);
                    Command.Parameters.AddWithValue("@JobTitle", employeedto.JobTitle);
                    Command.Parameters.Add("@HireDate", SqlDbType.Date).Value = employeedto.HireDate;
                    Command.Parameters.AddWithValue("@IsActive", employeedto.IsActive);
                    Connection.Open();
                    Command.ExecuteNonQuery();
                    return true;

                }
            }


            public static bool DeleteEmployee(int employeeid)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Employees_DeleteEmployees", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@EmployeeId", employeeid);

                    Connection.Open();

                    int rowsAffected = (int)Command.ExecuteScalar();
                    return (rowsAffected == 1);


                }
            }
        }
        public class Categories
        {

            public static List<CategoryDTO> GetAllCategories()
            {
                var CategoryList = new List<CategoryDTO>();
                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetAllCategories", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Connection.Open();


                        using (SqlDataReader reader = Command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //CategoryList.Add(new CategoryDTO
                                //(
                                //    reader.GetInt32(reader.GetOrdinal("CategoryId")),
                                //    reader.GetString(reader.GetOrdinal("CategoryName")),
                                //    reader.GetString(reader.GetOrdinal("Description"))
                                   


                                //));
                               CategoryList.Add(new CategoryDTO(
                                      reader.GetInt32(reader.GetOrdinal("CategoryID")),
                                      reader.GetString(reader.GetOrdinal("CategoryName")),
                                      reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description"))
                                ));

                            }
                        }


                    }
                    return CategoryList;

                }


            }



            public static CategoryDTO GetCategoryById(int categoryid)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("SP_GetCategoryById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@CategoryId", categoryid);

                    Connection.Open();
                    using (var reader = Command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new CategoryDTO
                            (

                                    reader.GetInt32(reader.GetOrdinal("CategoryId")),
                                    reader.GetString(reader.GetOrdinal("CategoryName")),
                                    reader.GetString(reader.GetOrdinal("Description"))
                                    
                            );
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }



            public static int AddCategory(CategoryDTO categorydto)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                {
                    using (var Command = new SqlCommand("SP_AddNewCategory", Connection))
                    {

                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@CategoryName", categorydto.CategoryName);
                        Command.Parameters.AddWithValue("@Description", categorydto.Description);
                       
                        //Command.Parameters.AddWithValue("@DateOfBirth", memberDto.DateOfBirth);
                        //Command.Parameters.AddWithValue("@Membershipdate", memberDto.MemberhipDate);
                        //Command.Parameters.AddWithValue("@IsActive", employeedto.IsActive);

                        var outputIdParam = new SqlParameter("@NewCategoryId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(outputIdParam);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        return (int)outputIdParam.Value;


                    }


                }


            }
            public static bool UpdateCategories(CategoryDTO categorydto)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("SP_UpdateCategories", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@CategoryId", categorydto.CategoryID);
                    Command.Parameters.AddWithValue("@CategoryName", categorydto.CategoryName);
                    Command.Parameters.AddWithValue("@Description", categorydto.Description);
                    Connection.Open();
                    Command.ExecuteNonQuery();
                    return true;

                }
            }

            public static bool DeleteCategory(int categoryid)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("SP_DeleteCategory", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@CategoryId", categoryid);

                    Connection.Open();

                    int rowsAffected = (int)Command.ExecuteScalar();
                    return (rowsAffected == 1);


                }
            }

        }
        public class Authors
        {

            public static List<AuthorDto> GetAllAuthors()
            {
                var AuthorList = new List<AuthorDto>();
                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand ("sp_Authors_GetAllAuthors", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Connection.Open();


                        using (SqlDataReader reader = Command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //CategoryList.Add(new CategoryDTO
                                //(
                                //    reader.GetInt32(reader.GetOrdinal("CategoryId")),
                                //    reader.GetString(reader.GetOrdinal("CategoryName")),
                                //    reader.GetString(reader.GetOrdinal("Description"))



                                //));
                                AuthorList.Add(new AuthorDto(
                                       reader.GetInt32(reader.GetOrdinal("AuthorId")),
                                       reader.GetString(reader.GetOrdinal("FullName")),
                                       reader.GetDateTime(reader.GetOrdinal("BirthDate")),
                                       reader.GetString(reader.GetOrdinal("Country")),
                                       reader.GetString(reader.GetOrdinal("Biography"))
                                       )
                                 );

                            }
                        }


                    }
                    return AuthorList;

                }


            }



            public static AuthorDto GetAuthorById(int MemberId)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("SP_Authors_GetAuthorById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@AuthorId", MemberId);

                    Connection.Open();
                    using (var reader = Command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new AuthorDto
                            (



                                    reader.GetInt32(reader.GetOrdinal("AuthorID")),
                                    reader.GetString(reader.GetOrdinal("FullName")),
                                    reader.GetDateTime(reader.GetOrdinal("BirthDate")),
                                    reader.GetString(reader.GetOrdinal("Country")),
                                    reader.GetString(reader.GetOrdinal("Biography"))
                                    
                            );
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }



            public static int AddAuthors(AuthorDto authordto)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                {
                    using (var Command = new SqlCommand("sp_Authors_AddNewAuthors", Connection))
                    {

                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@FullName", authordto.FullName);
                        Command.Parameters.Add("@BirthDate", SqlDbType.Date).Value = authordto.BirthDate;
                        Command.Parameters.AddWithValue("@Country", authordto.Country);
                        Command.Parameters.AddWithValue("@Biography", authordto.Biography);

                        //Command.Parameters.AddWithValue("@DateOfBirth", memberDto.DateOfBirth);
                        //Command.Parameters.AddWithValue("@Membershipdate", memberDto.MemberhipDate);
                        //Command.Parameters.AddWithValue("@IsActive", employeedto.IsActive);

                        var outputIdParam = new SqlParameter("@NewAuthorId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(outputIdParam);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        return (int)outputIdParam.Value;


                    }


                }


            }



            public static bool UpdateAuthors(AuthorDto authordto)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Authors_UpdateAuthor", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@AuthorId", authordto.Id);
                    Command.Parameters.AddWithValue("@FullName", authordto.FullName);
                    Command.Parameters.Add("@BirthDate", SqlDbType.Date).Value = authordto.BirthDate;
                    Command.Parameters.AddWithValue("@Country", authordto.Country);
                    Command.Parameters.AddWithValue("@Biography", authordto.Biography);

                    Connection.Open();
                    Command.ExecuteNonQuery();
                    return true;

                }
            }

            public static bool DeleteAuthors(int authorid)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Authors_DeleteAuthors", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@AuthorId", authorid);

                    Connection.Open();

                    int rowsAffected = (int)Command.ExecuteScalar();
                    return (rowsAffected == 1);


                }
            }

        }
        public class Publishers
        {


            public static List<PublisherDto> GetAllPublishers()
            {
                var PublisherList = new List<PublisherDto>();
                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("sp_Publishers_GetAllPublishers", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Connection.Open();


                        using (SqlDataReader reader = Command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //CategoryList.Add(new CategoryDTO
                                //(
                                //    reader.GetInt32(reader.GetOrdinal("CategoryId")),
                                //    reader.GetString(reader.GetOrdinal("CategoryName")),
                                //    reader.GetString(reader.GetOrdinal("Description"))



                                //));
                                PublisherList.Add(new PublisherDto(
                                       reader.GetInt32(reader.GetOrdinal("PublisherId")),
                                       reader.GetString(reader.GetOrdinal("PublisherName")),
                                       reader.GetString(reader.GetOrdinal("Phone")),
                                       reader.GetString(reader.GetOrdinal("Email")),
                           
                                       reader.GetString(reader.GetOrdinal("Address"))

                                       ));

                            }
                        }


                    }
                    return PublisherList;

                }


            }



            public static PublisherDto GetPublisherById(int PublisherId)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Publishers_GetPublisherById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@PublisherId", PublisherId);

                    Connection.Open();
                    using (var reader = Command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new PublisherDto
                            (



                                    reader.GetInt32(reader.GetOrdinal("PublisherID")),
                                    reader.GetString(reader.GetOrdinal("PublisherName")),
                                    reader.GetString(reader.GetOrdinal("Phone")),
                                    reader.GetString(reader.GetOrdinal("Email")),
                           
                                    reader.GetString(reader.GetOrdinal("Address"))


                            );
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }



            public static int AddPublishers(PublisherDto publisherdto)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                {
                    using (var Command = new SqlCommand("sp_Publishers_AddNewPublishers", Connection))
                    {

                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@Name", publisherdto.Name);
                        //Command.Parameters.Add("@Phone", SqlDbType.Date).Value = publisherdto.Phone;
                        Command.Parameters.AddWithValue("@Phone", publisherdto.Phone);

                        Command.Parameters.AddWithValue("@Email", publisherdto.Email);
 
                        Command.Parameters.AddWithValue("@Address", publisherdto.Address);

                        //Command.Parameters.AddWithValue("@DateOfBirth", memberDto.DateOfBirth);
                        //Command.Parameters.AddWithValue("@Membershipdate", memberDto.MemberhipDate);
                        //Command.Parameters.AddWithValue("@IsActive", employeedto.IsActive);

                        var outputIdParam = new SqlParameter("@NewPublisherId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(outputIdParam);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        return (int)outputIdParam.Value;


                    }


                }


            }



            public static bool UpdatePublishers(PublisherDto publisherdto)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Publishers_UpdatePublishers", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PublisherId", publisherdto.Id);
                    Command.Parameters.AddWithValue("@PublisherName", publisherdto.Name);
                    Command.Parameters.AddWithValue("@Phone", publisherdto.Phone);
                    Command.Parameters.AddWithValue("@Email", publisherdto.Email);

           
                    Command.Parameters.AddWithValue("@Address", publisherdto.Address);

                    Connection.Open();
                    Command.ExecuteNonQuery();
                    return true;

                }
            }

            public static bool DeletePublishers(int publisherid)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Publishers_DeletePublishers", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@PublisherId", publisherid);

                    Connection.Open();

                    int rowsAffected = (int)Command.ExecuteScalar();
                    return (rowsAffected == 1);


                }
            }



        }
        public class Books
        {
            public static List<BookDto> GetAllBooks()
            {
                var BookList = new List<BookDto>();
                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("sp_Books_GetAllBooks", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Connection.Open();


                        using (SqlDataReader reader = Command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //CategoryList.Add(new CategoryDTO
                                //(
                                //    reader.GetInt32(reader.GetOrdinal("CategoryId")),
                                //    reader.GetString(reader.GetOrdinal("CategoryName")),
                                //    reader.GetString(reader.GetOrdinal("Description"))



                                //));
                                BookList.Add(new BookDto(
                                       reader.GetInt32(reader.GetOrdinal("BookID")),
                                       reader.GetString(reader.GetOrdinal("Title")),

                                       reader.GetString(reader.GetOrdinal("ISBN")),

                                       reader.GetInt16(reader.GetOrdinal("PublicationYear")),
                                       reader.GetString(reader.GetOrdinal("Edition")),

                                       reader.GetString(reader.GetOrdinal("Language")),
                                       reader.GetInt16(reader.GetOrdinal("Pages")),
                                       reader.GetString(reader.GetOrdinal("Description")),
                                       reader.GetInt32(reader.GetOrdinal("CategoryID")),
                                       reader.GetInt32(reader.GetOrdinal("PublisherID"))


                                       ));

                            }
                        }


                    }
                    return BookList;

                }


            }



            public static BookDto GetBookById(int bookId)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Books_GetBookById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@BookId", bookId);

                    Connection.Open();
                    using (var reader = Command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new BookDto
                            (


                                       reader.GetInt32(reader.GetOrdinal("BookID")),
                                       reader.GetString(reader.GetOrdinal("Title")),

                                       reader.GetString(reader.GetOrdinal("ISBN")),

                                       reader.GetInt16(reader.GetOrdinal("PublicationYear")),
                                       reader.GetString(reader.GetOrdinal("Edition")),

                                       reader.GetString(reader.GetOrdinal("Language")),
                                       reader.GetInt16(reader.GetOrdinal("Pages")),
                                       reader.GetString(reader.GetOrdinal("Description")),
                                       reader.GetInt32(reader.GetOrdinal("CategoryID")),
                                       reader.GetInt32(reader.GetOrdinal("PublisherID"))
                            );
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }



            public static int AddBooks(BookDto bookdto)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                {
                    using (var Command = new SqlCommand("sp_Books_AddNewBooks", Connection))
                    {

                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@Title", bookdto.Title);

                        Command.Parameters.AddWithValue("@ISBN", bookdto.ISBN);
                        Command.Parameters.AddWithValue("@PublicationYear", bookdto.PublicationYear);
                        Command.Parameters.AddWithValue("@Edition", bookdto.Edition);
                        Command.Parameters.AddWithValue("@Language", bookdto.Language);
                        Command.Parameters.AddWithValue("@Pages", bookdto.Pages);

                        Command.Parameters.AddWithValue("@Description", bookdto.Description);
                        Command.Parameters.AddWithValue("@CategoryId", bookdto.CategoryId);
                        Command.Parameters.AddWithValue("@PublisherID", bookdto.PublisherId);

                        //Command.Parameters.AddWithValue("@DateOfBirth", memberDto.DateOfBirth);
                        //Command.Parameters.AddWithValue("@Membershipdate", memberDto.MemberhipDate);
                        //Command.Parameters.AddWithValue("@IsActive", employeedto.IsActive);

                        var outputIdParam = new SqlParameter("@NewBookId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(outputIdParam);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        return (int)outputIdParam.Value;


                    }


                }


            }



            public static bool UpdateBooks(BookDto bookdto)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Books_UpdateBooks", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BookId", bookdto.Id);
                    Command.Parameters.AddWithValue("@Title", bookdto.Title);

                    Command.Parameters.AddWithValue("@ISBN", bookdto.ISBN);
                    Command.Parameters.AddWithValue("@@PublicationYear", bookdto.PublicationYear);

                    Command.Parameters.AddWithValue("@Edition", bookdto.Edition);
                    Command.Parameters.AddWithValue("@Language", bookdto.Language);
                    Command.Parameters.AddWithValue("@Pages", bookdto.Pages);

                    Command.Parameters.AddWithValue("@Descripation", bookdto.Description);
                    Command.Parameters.AddWithValue("@CategoryId", bookdto.CategoryId);
                    Command.Parameters.AddWithValue("@PublisherId", bookdto.PublicationYear);


                    Connection.Open();
                    Command.ExecuteNonQuery();
                    return true;

                }
            }


            public static bool DeleteBooks(int bookid)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Books_DeleteBooks", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@BookId", bookid);

                    Connection.Open();

                    int rowsAffected = (int)Command.ExecuteScalar();
                    return (rowsAffected == 1);


                }
            }


        }
        public class BookCopies
        {



            public static List<BookCopyDto> GetAllBookCopies()
            {
                var BookCopyList = new List<BookCopyDto>();
                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("sp_BookCopies_GetAllBookCopies", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Connection.Open();


                        using (SqlDataReader reader = Command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //CategoryList.Add(new CategoryDTO
                                //(
                                //    reader.GetInt32(reader.GetOrdinal("CategoryId")),
                                //    reader.GetString(reader.GetOrdinal("CategoryName")),
                                //    reader.GetString(reader.GetOrdinal("Description"))



                                //));
                                BookCopyList.Add(new BookCopyDto(

                                       reader.GetInt32(reader.GetOrdinal("CopyID")),
                                       reader.GetInt32(reader.GetOrdinal("BookID")),
                                       reader.GetString(reader.GetOrdinal("Barcode")),
                                       reader.GetString(reader.GetOrdinal("ShelfNumber")),
                                       reader.GetString(reader.GetOrdinal("Status")),

                                    reader.GetDateTime(reader.GetOrdinal("CreatedAt"))



                                       ));

                            }
                        }


                    }
                    return BookCopyList;

                }


            }



            public static BookCopyDto GetBookCopyById(int bookCopyId)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_BookCopies_GetBookCopyById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@CopyID", bookCopyId);

                    Connection.Open();
                    using (var reader = Command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new BookCopyDto
                            (

                                       reader.GetInt32(reader.GetOrdinal("CopyID")),
                                       reader.GetInt32(reader.GetOrdinal("BookID")),
                                       reader.GetString(reader.GetOrdinal("Barcode")),
                                       reader.GetString(reader.GetOrdinal("ShelfNumber")),
                                       reader.GetString(reader.GetOrdinal("Status")),
                                       reader.GetDateTime(reader.GetOrdinal("CreatedAt"))

                            );
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }



            public static int AddBookCopies(BookCopyDto bookcopydto)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                {
                    using (var Command = new SqlCommand("sp_BookCopies_AddNewBookCopies", Connection))
                    {

                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@CopyID", bookcopydto.CopyID);
                        Command.Parameters.AddWithValue("@BookID", bookcopydto.BookID);
                        Command.Parameters.AddWithValue("@Barcode", bookcopydto.Barcode);
                        Command.Parameters.AddWithValue("@ShelfNumber", bookcopydto.ShelfNumber);
                        Command.Parameters.AddWithValue("@Status", bookcopydto.Status);
                        Command.Parameters.AddWithValue("@CreatedAt", bookcopydto.CreatedAt);

                        

                        //Command.Parameters.AddWithValue("@DateOfBirth", memberDto.DateOfBirth);
                        //Command.Parameters.AddWithValue("@Membershipdate", memberDto.MemberhipDate);
                        //Command.Parameters.AddWithValue("@IsActive", employeedto.IsActive);

                        var outputIdParam = new SqlParameter("@NewBookCopyId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(outputIdParam);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        return (int)outputIdParam.Value;


                    }


                }


            }



            public static bool UpdateBookCopies(BookCopyDto bookcopydto)
            {
                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_BookCopies_UpdateBookCopies", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@CopyID", bookcopydto.CopyID);
                    Command.Parameters.AddWithValue("@BookID", bookcopydto.BookID);
                    Command.Parameters.AddWithValue("@Barcode", bookcopydto.Barcode);
                    Command.Parameters.AddWithValue("@ShelfNumber", bookcopydto.ShelfNumber);

                    Command.Parameters.AddWithValue("@Status", bookcopydto.Status);
                    Command.Parameters.AddWithValue("@CreatedAt", bookcopydto.CreatedAt);


                    Connection.Open();
                    Command.ExecuteNonQuery();
                    return true;

                }
            }


            public static bool DeleteBookCopy(int bookcopyid)
            {

                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_BookCopies_DeleteBookCopies", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@CopyID", bookcopyid);

                    Connection.Open();

                    int rowsAffected = (int)Command.ExecuteScalar();
                    return (rowsAffected == 1);


                }
            }


        }
        public class BookAuthors
        {
            public static bool AddBookAuthor(BookAuthorDto bookAuthorDto)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(_ConnectionString))
                    using (SqlCommand command = new SqlCommand("sp_BookAuthors_AddNewBookAuthor", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.Add("@BookID", SqlDbType.Int).Value = bookAuthorDto.BookID;
                        command.Parameters.Add("@AuthorID", SqlDbType.Int).Value = bookAuthorDto.AuthorID;

                        connection.Open();
                        command.ExecuteNonQuery();

                        return true;
                    }
                }
                catch
                {
                    return false;
                }
            }
         

            public static List<BookAuthorDto> GetAllBookAuthors()
            {
                List<BookAuthorDto> list = new List<BookAuthorDto>();

                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("sp_BookAuthors_GetAllBookAuthors", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new BookAuthorDto
                                {
                                    BookID = (int)reader["BookID"],
                                    AuthorID = (int)reader["AuthorID"]
                                });
                            }
                        }
                    }
                }

                return list;
            }

            public static BookAuthorDto GetBookAuthorById(int bookId, int authorId)
            {
                BookAuthorDto bookAuthor = null;

                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("sp_BookAuthors_GetBookAuthorById", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@BookID", bookId);
                        command.Parameters.AddWithValue("@AuthorID", authorId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bookAuthor = new BookAuthorDto
                                {
                                    BookID = (int)reader["BookID"],
                                    AuthorID = (int)reader["AuthorID"]
                                };
                            }
                        }
                    }
                }

                return bookAuthor;
            }

            public static bool UpdateBookAuthor(int oldBookId, int oldAuthorId, BookAuthorDto bookAuthorDto)
            {
                int RowsAffected = 0;

                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("sp_BookAuthors_UpdateBookAuthor", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@OldBookID", oldBookId);
                        command.Parameters.AddWithValue("@OldAuthorID", oldAuthorId);

                        command.Parameters.AddWithValue("@NewBookID", bookAuthorDto.BookID);
                        command.Parameters.AddWithValue("@NewAuthorID", bookAuthorDto.AuthorID);

                        connection.Open();

                        RowsAffected = command.ExecuteNonQuery();
                    }
                }

                return RowsAffected > 0;
            }

            //public static bool DeleteBookAuthor(int bookId, int authorId)
            //{
            //    int RowsAffected = 0;

            //    using (SqlConnection connection = new SqlConnection(_ConnectionString))
            //    {
            //        using (SqlCommand command = new SqlCommand("sp_BookAuthors_DeleteBookAuthor", connection))
            //        {
            //            command.CommandType = CommandType.StoredProcedure;

            //            command.Parameters.AddWithValue("@BookID", bookId);
            //            command.Parameters.AddWithValue("@AuthorID", authorId);

            //            connection.Open();

            //            RowsAffected = command.ExecuteNonQuery();
            //        }
            //    }

            //    return RowsAffected > 0;
            //}

            public static bool DeleteBookAuthor(int bookId, int authorId)
            {
                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("sp_BookAuthors_DeleteBookAuthor", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                        command.Parameters.Add("@AuthorID", SqlDbType.Int).Value = authorId;

                        connection.Open();

                        command.ExecuteNonQuery();

                        return true;
                    }
                }
            }

        }
        public class Borrowings
        {

            public static int BorrowBook(BorrowingDto borrowingDto)
            {
                int NewBorrowingID = -1;

                using (var Connection = new SqlConnection(_ConnectionString))
                using (var Command = new SqlCommand("sp_Borrowings_BorrowBook", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MemberID", borrowingDto.MemberID);
                    Command.Parameters.AddWithValue("@CopyID", borrowingDto.CopyID);
                    Command.Parameters.AddWithValue("@EmployeeID", borrowingDto.EmployeeID);

                    SqlParameter outputId = new SqlParameter("@NewBorrowingID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    Command.Parameters.Add(outputId);

                    Connection.Open();

                    Command.ExecuteNonQuery();

                    NewBorrowingID = (int)outputId.Value;
                }

                return NewBorrowingID;
            }




            public static bool ReturnBook(int BorrowingID)
            {
                bool IsReturned = false;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Borrowings_ReturnBook", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BorrowingID", BorrowingID);

                    Connection.Open();

                    IsReturned = Command.ExecuteNonQuery() > 0;
                }

                return IsReturned;
            }

            public static List<BorrowingDto> GetAllBorrowings()
            {
                List<BorrowingDto> BorrowingsList = new List<BorrowingDto>();

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Borrowings_GetAllBorrowings", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            BorrowingsList.Add(new BorrowingDto(
                                Reader.GetInt32(Reader.GetOrdinal("BorrowingID")),
                                Reader.GetInt32(Reader.GetOrdinal("MemberID")),
                                Reader.GetInt32(Reader.GetOrdinal("CopyID")),
                                Reader.GetInt32(Reader.GetOrdinal("EmployeeID")),
                                Reader.GetDateTime(Reader.GetOrdinal("BorrowDate")),
                                Reader.GetDateTime(Reader.GetOrdinal("DueDate")),
                                Reader.IsDBNull(Reader.GetOrdinal("ReturnDate"))
                                    ? null
                                    : Reader.GetDateTime(Reader.GetOrdinal("ReturnDate")),
                                Reader.GetString(Reader.GetOrdinal("Status"))
                            ));
                        }
                    }
                }

                return BorrowingsList;
            }

            public static BorrowingDto GetBorrowingById(int BorrowingID)
            {
                BorrowingDto borrowing = null;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Borrowings_GetBorrowingById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BorrowingID", BorrowingID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            borrowing = new BorrowingDto(
                                Reader.GetInt32(Reader.GetOrdinal("BorrowingID")),
                                Reader.GetInt32(Reader.GetOrdinal("MemberID")),
                                Reader.GetInt32(Reader.GetOrdinal("CopyID")),
                                Reader.GetInt32(Reader.GetOrdinal("EmployeeID")),
                                Reader.GetDateTime(Reader.GetOrdinal("BorrowDate")),
                                Reader.GetDateTime(Reader.GetOrdinal("DueDate")),
                                Reader.IsDBNull(Reader.GetOrdinal("ReturnDate"))
                                    ? null
                                    : Reader.GetDateTime(Reader.GetOrdinal("ReturnDate")),
                                Reader.GetString(Reader.GetOrdinal("Status"))
                            );
                        }
                    }
                }

                return borrowing;
            }


            public static List<BorrowingDto> GetBorrowingsByMember(int MemberID)
            {
                List<BorrowingDto> BorrowingsList = new List<BorrowingDto>();

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Borrowings_GetBorrowingsByMember", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MemberID", MemberID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            BorrowingsList.Add(new BorrowingDto(
                                Reader.GetInt32(Reader.GetOrdinal("BorrowingID")),
                                Reader.GetInt32(Reader.GetOrdinal("MemberID")),
                                Reader.GetInt32(Reader.GetOrdinal("CopyID")),
                                Reader.GetInt32(Reader.GetOrdinal("EmployeeID")),
                                Reader.GetDateTime(Reader.GetOrdinal("BorrowDate")),
                                Reader.GetDateTime(Reader.GetOrdinal("DueDate")),
                                Reader.IsDBNull(Reader.GetOrdinal("ReturnDate"))
                                    ? null
                                    : Reader.GetDateTime(Reader.GetOrdinal("ReturnDate")),
                                Reader.GetString(Reader.GetOrdinal("Status"))
                            ));
                        }
                    }
                }

                return BorrowingsList;
            }


            public static List<BorrowingDto> GetActiveBorrowings()
            {
                List<BorrowingDto> BorrowingsList = new List<BorrowingDto>();

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Borrowings_GetActiveBorrowings", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            BorrowingsList.Add(new BorrowingDto(
                                Reader.GetInt32(Reader.GetOrdinal("BorrowingID")),
                                Reader.GetInt32(Reader.GetOrdinal("MemberID")),
                                Reader.GetInt32(Reader.GetOrdinal("CopyID")),
                                Reader.GetInt32(Reader.GetOrdinal("EmployeeID")),
                                Reader.GetDateTime(Reader.GetOrdinal("BorrowDate")),
                                Reader.GetDateTime(Reader.GetOrdinal("DueDate")),
                                Reader.IsDBNull(Reader.GetOrdinal("ReturnDate"))
                                    ? null
                                    : Reader.GetDateTime(Reader.GetOrdinal("ReturnDate")),
                                Reader.GetString(Reader.GetOrdinal("Status"))
                            ));
                        }
                    }
                }

                return BorrowingsList;
            }

            public static bool DeleteBorrowing(int id)
            {
                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("sp_Borrowings_DeleteBorrowing", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@BorrowingID", id);

                        connection.Open();

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
        }
        public class Reservations
        {



            public static int ReserveBook(ReservationDto reservationDto)
            {
                int NewReservationID = -1;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Reservations_ReserveBook", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MemberID", reservationDto.MemberID);
                    Command.Parameters.AddWithValue("@BookID", reservationDto.BookID);

                    SqlParameter OutputParameter = new SqlParameter("@NewReservationID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    Command.Parameters.Add(OutputParameter);

                    Connection.Open();

                    Command.ExecuteNonQuery();

                    NewReservationID = (int)OutputParameter.Value;
                }

                return NewReservationID;
            }


            public static bool CancelReservation(int ReservationID)
            {
                bool IsCancelled = false;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Reservations_CancelReservation", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ReservationID", ReservationID);

                    Connection.Open();

                    IsCancelled = Command.ExecuteNonQuery() > 0;
                }

                return IsCancelled;
            }

            public static List<ReservationDto> GetAllReservations()
            {
                List<ReservationDto> ReservationsList = new List<ReservationDto>();

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Reservations_GetAllReservations", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            ReservationsList.Add(new ReservationDto(
                                Reader.GetInt32(Reader.GetOrdinal("ReservationID")),
                                Reader.GetInt32(Reader.GetOrdinal("MemberID")),
                                Reader.GetInt32(Reader.GetOrdinal("BookID")),
                                Reader.GetDateTime(Reader.GetOrdinal("ReservationDate")),
                                Reader.GetDateTime(Reader.GetOrdinal("ExpirationDate")),
                                Reader.GetString(Reader.GetOrdinal("Status"))
                            ));
                        }
                    }
                }

                return ReservationsList;
            }


            public static ReservationDto GetReservationById(int ReservationID)
            {
                ReservationDto reservation = null;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Reservations_GetReservationById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ReservationID", ReservationID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            reservation = new ReservationDto(
                                Reader.GetInt32(Reader.GetOrdinal("ReservationID")),
                                Reader.GetInt32(Reader.GetOrdinal("MemberID")),
                                Reader.GetInt32(Reader.GetOrdinal("BookID")),
                                Reader.GetDateTime(Reader.GetOrdinal("ReservationDate")),
                                Reader.GetDateTime(Reader.GetOrdinal("ExpirationDate")),
                                Reader.GetString(Reader.GetOrdinal("Status"))
                            );
                        }
                    }
                }

                return reservation;
            }



            public static List<ReservationDto> GetReservationsByMember(int MemberID)
            {
                List<ReservationDto> ReservationsList = new List<ReservationDto>();

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Reservations_GetReservationsByMember", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MemberID", MemberID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            ReservationsList.Add(new ReservationDto(
                                Reader.GetInt32(Reader.GetOrdinal("ReservationID")),
                                Reader.GetInt32(Reader.GetOrdinal("MemberID")),
                                Reader.GetInt32(Reader.GetOrdinal("BookID")),
                                Reader.GetDateTime(Reader.GetOrdinal("ReservationDate")),
                                Reader.GetDateTime(Reader.GetOrdinal("ExpirationDate")),
                                Reader.GetString(Reader.GetOrdinal("Status"))
                            ));
                        }
                    }
                }

                return ReservationsList;
            }

            public static List<ReservationDto> GetActiveReservations()
            {
                List<ReservationDto> ReservationsList = new List<ReservationDto>();

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Reservations_GetActiveReservations", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            ReservationsList.Add(new ReservationDto(
                                Reader.GetInt32(Reader.GetOrdinal("ReservationID")),
                                Reader.GetInt32(Reader.GetOrdinal("MemberID")),
                                Reader.GetInt32(Reader.GetOrdinal("BookID")),
                                Reader.GetDateTime(Reader.GetOrdinal("ReservationDate")),
                                Reader.GetDateTime(Reader.GetOrdinal("ExpirationDate")),
                                Reader.GetString(Reader.GetOrdinal("Status"))
                            ));
                        }
                    }
                }

                return ReservationsList;
            }

            public static bool DeleteReservation(int reservationID)
            {
                bool IsDeleted = false;

                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("sp_Reservations_DeleteReservation", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@ReservationID", reservationID);

                        connection.Open();

                        IsDeleted = command.ExecuteNonQuery() > 0;
                    }
                }

                return IsDeleted;
            }

        }
        public class Fines
        {

            public static int AddNewFine(FineDto fineDto)
            {
                int NewFineID = -1;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Fines_AddNewFine", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BorrowingID", fineDto.BorrowingID);
                    Command.Parameters.AddWithValue("@LateDays", fineDto.LateDays);
                    Command.Parameters.AddWithValue("@Amount", fineDto.Amount);
                    Command.Parameters.AddWithValue("@IsPaid", fineDto.IsPaid);

                    if (fineDto.PaymentDate.HasValue)
                        Command.Parameters.AddWithValue("@PaymentDate", fineDto.PaymentDate.Value);
                    else
                        Command.Parameters.AddWithValue("@PaymentDate", DBNull.Value);

                    SqlParameter OutputParameter = new SqlParameter("@NewFineID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    Command.Parameters.Add(OutputParameter);

                    Connection.Open();

                    Command.ExecuteNonQuery();

                    NewFineID = (int)OutputParameter.Value;
                }

                return NewFineID;
            }


            public static bool UpdateFine(FineDto fineDto)
            {
                int RowsAffected = 0;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Fines_UpdateFine", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@FineID", fineDto.FineID);
                    Command.Parameters.AddWithValue("@BorrowingID", fineDto.BorrowingID);
                    Command.Parameters.AddWithValue("@LateDays", fineDto.LateDays);
                    Command.Parameters.AddWithValue("@Amount", fineDto.Amount);
                    Command.Parameters.AddWithValue("@IsPaid", fineDto.IsPaid);

                    if (fineDto.PaymentDate.HasValue)
                        Command.Parameters.AddWithValue("@PaymentDate", fineDto.PaymentDate.Value);
                    else
                        Command.Parameters.AddWithValue("@PaymentDate", DBNull.Value);

                    Connection.Open();

                    RowsAffected = Command.ExecuteNonQuery();
                }

                return RowsAffected > 0;
            }


            public static List<FineDto> GetAllFines()
            {
                List<FineDto> FinesList = new List<FineDto>();

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Fines_GetAllFines", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            FinesList.Add(new FineDto(
                                Reader.GetInt32(Reader.GetOrdinal("FineID")),
                                Reader.GetInt32(Reader.GetOrdinal("BorrowingID")),
                                Reader.GetInt16(Reader.GetOrdinal("LateDays")),
                                Reader.GetDecimal(Reader.GetOrdinal("Amount")),
                                Reader.GetBoolean(Reader.GetOrdinal("IsPaid")),
                                Reader.IsDBNull(Reader.GetOrdinal("PaymentDate"))
                                    ? null
                                    : Reader.GetDateTime(Reader.GetOrdinal("PaymentDate"))
                            ));
                        }
                    }
                }

                return FinesList;
            }

            public static FineDto GetFineById(int FineID)
            {
                FineDto fine = null;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Fines_GetFineById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@FineID", FineID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            fine = new FineDto(
                                Reader.GetInt32(Reader.GetOrdinal("FineID")),
                                Reader.GetInt32(Reader.GetOrdinal("BorrowingID")),
                                Reader.GetInt16(Reader.GetOrdinal("LateDays")),
                                Reader.GetDecimal(Reader.GetOrdinal("Amount")),
                                Reader.GetBoolean(Reader.GetOrdinal("IsPaid")),
                                Reader.IsDBNull(Reader.GetOrdinal("PaymentDate"))
                                    ? null
                                    : Reader.GetDateTime(Reader.GetOrdinal("PaymentDate"))
                            );
                        }
                    }
                }

                return fine;
            }

            public static bool DeleteFine(int FineID)
            {
                bool IsDeleted = false;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Fines_DeleteFine", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@FineID", FineID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            IsDeleted = Convert.ToInt32(Reader["RowsAffected"]) > 0;
                        }
                    }
                }

                return IsDeleted;
            }


        }
        public class Settings
        {
            public static int AddSetting(SettingDto settingDto)
            {
                int NewSettingId = -1;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("sp_Settings_AddNewSetting", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        // احذف السطر ده
                        // Command.Parameters.AddWithValue("@SettingID", settingDto.SettingID);

                        Command.Parameters.AddWithValue("@DefaultBorrowDays", settingDto.DefaultBorrowDays);
                        Command.Parameters.AddWithValue("@FinePerDay", settingDto.FinePerDay);
                        Command.Parameters.AddWithValue("@MaxBorrowBooks", settingDto.MaxBorrowBooks);

                        SqlParameter outputId = new SqlParameter("@NewSettingId", SqlDbType.Int);
                        outputId.Direction = ParameterDirection.Output;
                        Command.Parameters.Add(outputId);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        NewSettingId = Convert.ToInt32(outputId.Value);
                    }
                }

                return NewSettingId;
            }
            //public static int AddSetting(SettingDto settingDto)
            //{
            //    int NewSettingId = -1;

            //    using (SqlConnection Connection = new SqlConnection(_ConnectionString))
            //    {
            //        using (SqlCommand Command = new SqlCommand("sp_Settings_AddNewSetting", Connection))
            //        {
            //            Command.CommandType = CommandType.StoredProcedure;

            //            Command.Parameters.AddWithValue("@SettingID", settingDto.SettingID);
            //            Command.Parameters.AddWithValue("@DefaultBorrowDays", settingDto.DefaultBorrowDays);
            //            Command.Parameters.AddWithValue("@FinePerDay", settingDto.FinePerDay);
            //            Command.Parameters.AddWithValue("@MaxBorrowBooks", settingDto.MaxBorrowBooks);

            //            SqlParameter outputId = new SqlParameter("@NewSettingId", SqlDbType.Int)
            //            {
            //                Direction = ParameterDirection.Output
            //            };

            //            Command.Parameters.Add(outputId);

            //            Connection.Open();
            //            Command.ExecuteNonQuery();

            //            NewSettingId = (int)outputId.Value;
            //        }
            //    }

            //    return NewSettingId;
            //}

            public static bool UpdateSetting(SettingDto settingDto)
            {
                int RowsAffected = 0;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("sp_Settings_UpdateSetting", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@SettingID", settingDto.SettingID);
                        Command.Parameters.AddWithValue("@DefaultBorrowDays", settingDto.DefaultBorrowDays);
                        Command.Parameters.AddWithValue("@FinePerDay", settingDto.FinePerDay);
                        Command.Parameters.AddWithValue("@MaxBorrowBooks", settingDto.MaxBorrowBooks);

                        Connection.Open();

                        RowsAffected = Command.ExecuteNonQuery();
                    }
                }

                return (RowsAffected > 0);
            }

            public static List<SettingDto> GetAllSettings()
            {
                List<SettingDto> SettingsList = new List<SettingDto>();

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Settings_GetAllSettings", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            SettingsList.Add(new SettingDto(
                                Reader.GetInt32(Reader.GetOrdinal("SettingID")),
                                Reader.GetByte(Reader.GetOrdinal("DefaultBorrowDays")),
                                Reader.GetDecimal(Reader.GetOrdinal("FinePerDay")),
                                Reader.GetByte(Reader.GetOrdinal("MaxBorrowBooks"))
                            ));
                        }
                    }
                }

                return SettingsList;
            }


            public static SettingDto GetSettingById(int SettingID)
            {
                SettingDto setting = null;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                using (SqlCommand Command = new SqlCommand("sp_Settings_GetSettingById", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SettingID", SettingID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            setting = new SettingDto(
                                Reader.GetInt32(Reader.GetOrdinal("SettingID")),
                                Reader.GetByte(Reader.GetOrdinal("DefaultBorrowDays")),
                                Reader.GetDecimal(Reader.GetOrdinal("FinePerDay")),
                                Reader.GetByte(Reader.GetOrdinal("MaxBorrowBooks"))
                            );
                        }
                    }
                }

                return setting;
            }


            public static bool DeleteSetting(int SettingID)
            {
                bool IsDeleted = false;

                using (SqlConnection Connection = new SqlConnection(_ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("sp_Settings_DeleteSetting", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@SettingID", SettingID);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                IsDeleted = Convert.ToInt32(Reader["RowsAffected"]) > 0;
                            }
                        }
                    }
                }

                return IsDeleted;
            }











        }
        
    }
    
}
