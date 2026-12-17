using System;
using System.Collections.Generic;
using System.Text;

namespace Avalon.Shared.Models
{
    public class Account
    {
        public uint Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}
