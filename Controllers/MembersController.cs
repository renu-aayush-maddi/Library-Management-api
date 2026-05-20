using LibraryManagement.API.Models.DTOs;
using LibraryManagement.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MembersController : ControllerBase
{
    private readonly IMemberService memberService;

    public MembersController(IMemberService memberService)
    {
        this.memberService = memberService;
    }

    [HttpPost]
    public ActionResult AddMember(AddMemberRequestDto dto)
    {
        try
        {
            memberService.AddMember(dto);
            return Ok(new{message ="Member added successfully"});
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public ActionResult<List<MemberResponseDto>> GetAllMembers()
    {
        try
        {
            var members = memberService.GetAllMembers();
            return Ok(members);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public ActionResult<MemberResponseDto> GetMemberById(int id)
    {
        try
        {
            var member = memberService.GetMemberById(id);

            if (member == null)
            {
                return NotFound("Member not found");
            }

            return Ok(member);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}