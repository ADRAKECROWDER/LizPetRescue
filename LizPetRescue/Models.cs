using Microsoft.EntityFrameworkCore;

namespace LizPetRescue
{
    // enum: gender options for a kitten
    public enum Gender
    {
        Female,
        Male
    }

    // class: uses encapsulation to keep each kitten's details private
    public class Kitten
    {
        // private fields: can only be changed inside this class
        private string name;
        private string age;
        private Gender sex;
        private string breed;
        private string notes;

        // constructor: sets the details when a kitten is created
        public Kitten(string name, string age, Gender sex, string breed, string notes)
        {
            this.name = name;
            this.age = age;
            this.sex = sex;
            this.breed = breed;
            this.notes = notes;
        }

        // public properties: let the form read the details, but not change them
        public string Name { get { return name; } }
        public string Age { get { return age; } }
        public Gender Sex { get { return sex; } }
        public string Breed { get { return breed; } }
        public string Notes { get { return notes; } }
    }

    // class: one adoption inquiry saved as a row in the database
    public class Inquiry
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public string Pets { get; set; } = "";
    }

    // inheritance: AdoptionContext inherits from Entity Framework's DbContext
    public class AdoptionContext : DbContext
    {
        // the Inquiries table in the database
        public DbSet<Inquiry> Inquiries => Set<Inquiry>();

        // polymorphism: overrides DbContext's method to connect to a SQL Server LocalDB database
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=LizPetRescueDb;Trusted_Connection=True;");
        }
    }
}
