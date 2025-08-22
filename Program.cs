
using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaBooking
{
    class Person
    {
        public string Name;
        public string Username;
        public string Password;
        public string Role;

        public bool Login(string username, string password)
        {
            return username == Username && password == Password;
        }
    }

    class Movie
    {
        public string Title;
        public int Duration;
        public string Description;
        public bool[] Seats;
        public int AvailableSeats;

        public Movie(string title, int duration, string description, int seatCount, int availableSeats)
        {
            Title = title;
            Duration = duration;
            Description = description;
            Seats = new bool[seatCount];
            AvailableSeats = availableSeats;
            for (int i = 0; i < seatCount; i++)
            {
                Seats[i] = i < availableSeats;
            }
        }

        public void ShowMovieAndSeats()
        {
            Console.WriteLine($"\nالفيلم: {Title} - {Duration} دقيقة");
            Console.WriteLine($"الوصف: {Description}");
            Console.WriteLine("المقاعد (true = متاح, false = محجوز):");

            for (int i = 0; i < Seats.Length; i++)
            {
                Console.Write(Seats[i] + " ");
            }
            Console.WriteLine("\n");
        }

        public void BookSeat(int seatNumber)
        {
            if (seatNumber < 1 || seatNumber > Seats.Length)
            {
                Console.WriteLine("رقم كرسي غير صالح!");
            }
            else if (!Seats[seatNumber - 1])
            {
                Console.WriteLine("الكرسي محجوز بالفعل!");
            }
            else
            {
                Seats[seatNumber - 1] = false;
                Console.WriteLine("تم حجز الكرسي بنجاح!");
            }
        }
    }

    class Hall
    {
        public string Name;
        public Movie MovieInHall;

        public Hall(string name, Movie movie)
        {
            Name = name;
            MovieInHall = movie;
        }
    }

    class Program
    {
        static void Main()
        {
         
            Person admin = new Person { Name = "Admin User", Username = "admin", Password = "1234", Role = "Admin" };
            Person customer = new Person { Name = "Customer User", Username = "user", Password = "1234", Role = "Customer" };

            List<Movie> movies = new List<Movie>
            {
                new Movie("الجزيرة", 150,"فيلم أكشن وجريمة", 55, 15),
                new Movie("كازابلانكا", 140, "فيلم أكشن وجريمة مصري", 60, 12),
                new Movie("الفيل الأزرق", 130, "فيلم نفسي وتشويق", 52, 18),
                new Movie("صعيدي في الجامعة الأمريكية", 120, "كوميديا خفيفة", 58, 14),
                new Movie("اللمبي", 110, "كوميديا شعبية", 54, 16)
            };

            List<Hall> halls = new List<Hall>
            {
                new Hall("قاعة 1", movies[0]),
                new Hall("قاعة 2", movies[1]),
                new Hall("قاعة 3", movies[2]),
                new Hall("قاعة 4", movies[3]),
                new Hall("قاعة 5", movies[4])
            };

            Console.Write("ادخل اسم المستخدم: ");
            string username = Console.ReadLine();
            Console.Write("ادخل كلمة المرور: ");
            string password = Console.ReadLine();

            Person currentUser = null;
            if (admin.Login(username, password)) currentUser = admin;
            else if (customer.Login(username, password)) currentUser = customer;

            if (currentUser == null)
            {
                Console.WriteLine("بيانات الدخول غير صحيحة!");
                return;
            }

            if (currentUser.Role == "Admin")
            {
                Console.WriteLine("\nمرحبا Admin! (القائمة مبدئية فقط)");
                Console.WriteLine("1. اضافة فيلم (غير مفعلة حاليا)");
                Console.WriteLine("2. عرض كل الحجوزات (غير مفعلة حاليا)");
                Console.WriteLine("3. تسجيل الخروج");
            }
            else
            {
                Console.WriteLine("\nمرحبا Customer!");
                Console.WriteLine("القاعات المتاحة:");
                for (int i = 0; i < halls.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {halls[i].Name} - {halls[i].MovieInHall.Title}");
                }

                Console.Write("اختر رقم القاعة: ");
                int hallChoice = Convert.ToInt32(Console.ReadLine());

                if (hallChoice >= 1 && hallChoice <= halls.Count)
                {
                    Hall selectedHall = halls[hallChoice - 1];
                    selectedHall.MovieInHall.ShowMovieAndSeats();
                    bool operationSuccesful = true;

                    try
                    {
                        Console.Write("ادخل (عدد) الكراسي التي تريد حجزها: ");
                        int numberOfSeats = int.Parse(Console.ReadLine());
                        Console.Write("ادخل (ارقام) الكراسي التي تريد حجزها: ");
                        string[] input = Console.ReadLine().Split();

                        int[] seatNum = new int[numberOfSeats];
                        for (int i = 0; i < seatNum.Length; i++)
                        {
                            seatNum[i] = int.Parse(input[i]);
                            selectedHall.MovieInHall.BookSeat(seatNum[i]);
                        }

                        
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("الرقم الذي ادخلته غير صحيح");
                        operationSuccesful = false;
                    }

                    if (operationSuccesful)
                    { 
                        Console.WriteLine("\nحالة المقاعد بعد الحجز:");
                        selectedHall.MovieInHall.ShowMovieAndSeats(); 
                    }
                }
                else
                {
                    Console.WriteLine("رقم القاعة غير صحيح!");
                }
            }
        }
    }
}
