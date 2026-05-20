using LibraryManagement.API.Models;
using LibraryManagement.API.Interfaces;
using System.Text.RegularExpressions;
using LibraryManagement.API.Data;
using LibraryManagement.API.Models.DTOs;

namespace LibraryManagement.API.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository memberRepository;
    private readonly AppDbContext context;

    public MemberService(IMemberRepository memberRepository ,  AppDbContext context)
    {
        this.memberRepository = memberRepository;
        this.context = context;
    }

    public List<MemberResponseDto> GetAllMembers()
    {
        return memberRepository
            .GetAllMembers()
            .Select(m => new MemberResponseDto
            {
                Memberid = m.Memberid,
                Fullname = m.Fullname,
                Email = m.Email,
                Phone = m.Phone,
                MembershipType = m.Membershiptype?.Typename ?? ""
            })
            .ToList();
    }

    public void AddMember(AddMemberRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Fullname))
        {
            throw new Exception("Name is required");
        }

        if (!Regex.IsMatch(dto.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            throw new Exception("Invalid email format");
        }

        if (!Regex.IsMatch(dto.Phone, @"^[0-9]{10}$"))
        {
            throw new Exception("Phone number must contain 10 digits");
        }

        Membershiptype? membershipType = context.Membershiptypes
            .FirstOrDefault(m => m.Membershiptypeid == dto.Membershiptypeid);

        if (membershipType == null)
        {
            throw new Exception("Invalid membership type");
        }

        bool emailExists = context.Members.Any(m => m.Email == dto.Email);

        if (emailExists)
        {
            throw new Exception("Email already exists");
        }

        bool phoneExists = context.Members.Any(m => m.Phone == dto.Phone);

        if (phoneExists)
        {
            throw new Exception("Phone number already exists");
        }

        Member member = new Member()
        {
            Fullname = dto.Fullname,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            Membershiptypeid = dto.Membershiptypeid,
            Isactive = true,
            Createdat = DateTime.Now
        };

        memberRepository.AddMember(member);
    }

    public MemberResponseDto? GetMemberById(int memberId)
    {
        Member? member = memberRepository.GetMemberById(memberId);

        if (member == null)
        {
            return null;
        }

        return new MemberResponseDto
        {
            Memberid = member.Memberid,
            Fullname = member.Fullname,
            Email = member.Email,
            Phone = member.Phone,
            MembershipType = member.Membershiptype?.Typename ?? ""
        };
    }

    public Member? SearchMember(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            throw new Exception("Keyword is required");
        }

        return memberRepository.SearchMember(keyword);
    }

    public void DeactivateMember(int memberId)
    {
        Member? member = memberRepository.GetMemberById(memberId);

        if (member == null)
        {
            throw new Exception("Member not found");
        }

        memberRepository.DeactivateMember(member);
    }

    public void UpdateMembership(int memberId, int membershipTypeId)
    {
        Member? member = memberRepository.GetMemberById(memberId);

        if (member == null)
        {
            throw new Exception("Member not found");
        }

        Membershiptype? membershipType = context.Membershiptypes
            .FirstOrDefault(m => m.Membershiptypeid == membershipTypeId);

        if (membershipType == null)
        {
            throw new Exception("Invalid membership type");
        }

        member.Membershiptypeid = membershipTypeId;

        memberRepository.UpdateMember(member);
    }
}