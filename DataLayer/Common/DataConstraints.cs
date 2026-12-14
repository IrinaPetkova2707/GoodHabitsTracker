using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Common
{
    public static class DataConstants
    {
        public static class User
        {
            public const int FirstNameMaxLength = 50;
            public const int FirstNameMinLength = 2;
            public const int LastNameMaxLength = 50;
            public const int LastNameMinLength = 2;
        }

        public static class Category
        {
            public const int NameMaxLength = 50;
            public const int NameMinLength = 3;
        }

        public static class Habit
        {
            public const int TitleMaxLength = 100;
            public const int TitleMinLength = 3;
            public const int DescriptionMaxLength = 500;
        }

        public static class HabitLog
        {
            public const int NoteMaxLength = 250;
        }

        public static class Challenge
        {
            public const int TitleMaxLength = 100;
            public const int TitleMinLength = 5;
            public const int DescriptionMaxLength = 1000;
            public const int DescriptionMinLength = 10;
        }
    }
}
