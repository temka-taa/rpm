using System;
using System.Collections.Generic;
using System.Text;

namespace rpm
{
    class currus
    {
        public static int Id { get; set; } = 0;
        public static string? Name { get; set; } = "Гость";
        public static int Role { get; set; } = 0; // 0-гость, 1-юзер, 2-админ
        public static string? Email { get; set; } = "test@test.com";
    }
}
