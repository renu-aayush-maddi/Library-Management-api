using LibraryManagement.API.Models.DTOs;

namespace LibraryManagement.API.Interfaces;

public interface IMemberService
{
    void AddMember(AddMemberRequestDto dto);

    List<MemberResponseDto> GetAllMembers();

    MemberResponseDto? GetMemberById(int id);
}