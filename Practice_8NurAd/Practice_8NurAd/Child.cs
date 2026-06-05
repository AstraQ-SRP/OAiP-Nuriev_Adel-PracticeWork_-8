using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_8NurAd
{
    public class Child
    {
        private int id;
        private string name;
        private int age;
        private int group;
        private string mentor;

        public int Id
        {
            get { return id; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Id),
                        "Id не может быть отрицательным либо равным 0!");
                id = value;
            }
        }
        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException(nameof(Name), "Имя не может отсутствовать!");
                if (value.Trim().Length < 2 || value.Trim().Length > 200)
                    throw new ArgumentOutOfRangeException(nameof(Name),
                        "ФИО ребенка должно содержать от 2 до 200 символов");
                string[] partsOfName = value.Trim().Split(' ');
                if (partsOfName.Length < 1)
                    throw new ArgumentOutOfRangeException(nameof(Name),
                        "ФИО ребенка должно содержать хотя бы имя");
                name = value;
            }
        }
        public int Age
        {
            get { return age; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Age),
                        "Возраст не может быть отрицательным либо равным 0!");
                if (value > 10)
                    throw new ArgumentOutOfRangeException(nameof(Age),
                        "В детском саду не могут быть дети старше 10 лет!");
                age = value;
            }
        }
        public int Group
        {
            get { return group; }
            set
            {
                if (value <= 0 || value > 30)
                    throw new ArgumentOutOfRangeException(nameof(Group),
                        "В детском саду не может быть более 30 групп, либо не быть вовсе!");
                group = value;
            }
        }
        public string Mentor
        {
            get { return mentor; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException(nameof(Mentor), "Имя не может отсутствовать!");
                if (value.Trim().Length < 2 || value.Trim().Length > 200)
                    throw new ArgumentOutOfRangeException(nameof(Mentor),
                        "ФИО воспитателя должно содержать от 2 до 200 символов");
                string[] partsOfName = value.Trim().Split(' ');
                if (partsOfName.Length < 1)
                    throw new ArgumentOutOfRangeException(nameof(Mentor),
                        "ФИО воспитателя должно содержать хотя бы имя");
                mentor = value;
            }
        }
        public Child() : this(1, "Неизвестно", 5, 1, "Неизвестно") { }
        public Child(int id, string name, int age, int group, string mentor)
        {
            Id = id;
            Name = name;
            Age = age;
            Group = group;
            Mentor = mentor;
        }
        public override string ToString()
        {
            return $"{Id}, {Name}, возраст: {Age}, группа: {Group}, воспитатель: {Mentor}";
        }
    }
}
