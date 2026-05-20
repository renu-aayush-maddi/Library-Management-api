using System;
using System.Collections.Generic;

namespace LibraryManagement.API.Models;

public partial class Member
{
    public int Memberid { get; set; }

    public string Fullname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Address { get; set; }

    public int Membershiptypeid { get; set; }

    public bool? Isactive { get; set; }

    public DateOnly? Joineddate { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Membershiptype Membershiptype { get; set; } = null!;

}
