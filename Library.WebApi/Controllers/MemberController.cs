using AutoMapper;
using Library.BusinessLayer.Abstract;
using Library.DtoLayer.Members;
using Library.EntityLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]

    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;
        private readonly IMapper _mapper;

        public MemberController(IMemberService memberService, IMapper mapper)
        {
            _memberService = memberService;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult> GetAllMembers()
        {

            var members = await _memberService.TGetListAsync();
            var memberDto = _mapper.Map<List<MemberDto>>(members);
            return Ok(memberDto);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetMemberAsync(int id)
        {
            var member = await _memberService.TGetByIdAsync(id);
            var memberDto = _mapper.Map<MemberDto>(member);
            return Ok(memberDto);
        }
        [HttpPost]
        public async Task<ActionResult> AddMemberAsync(MemberAddDto memberDto)
        {
            var member = _mapper.Map<Member>(memberDto);
            await _memberService.TInsertAsync(member);
            return Ok();
        }
        [HttpPut]
        public async Task<ActionResult> UpdateMemberAsync(MemberUpdateDto memberDto)
        {
            var member = _mapper.Map<Member>(memberDto);
            await _memberService.TUpdateAsync(member);
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMemberAsync(int id) { 
             var member = await _memberService.TGetByIdAsync(id);
            if (member == null) { 
            return NotFound();
            }
            else
            {
                await _memberService.TDeleteAsync(member);
                return Ok();
            }
        }
    }
}
