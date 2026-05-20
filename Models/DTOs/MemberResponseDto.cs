namespace LibraryManagement.API.Models.DTOs;

public class MemberResponseDto
{
    public int Memberid { get; set; }

    public string Fullname { get; set; }

    public string Email { get; set; }

    public string Phone { get; set; }

    public string MembershipType { get; set; }
}