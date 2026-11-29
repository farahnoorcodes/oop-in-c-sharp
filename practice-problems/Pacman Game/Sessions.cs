
using System;
using System.IO;

namespace Pacman_Game
{
    internal static class Sessions
    {
        public static string Username = "";
        public static string DbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "users.txt");
    }
}
