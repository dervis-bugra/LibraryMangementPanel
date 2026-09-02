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
        public ActionResult GetAllMembers()
        {

            var members = _memberService.TGetList();
            var memberDto = _mapper.Map<List<MemberDto>>(members);
            return Ok(memberDto);
        }
        [HttpGet("{id}")]
        public ActionResult GetMember(int id)
        {
            var member = _memberService.TGetById(id);
            var memberDto = _mapper.Map<MemberDto>(member);
            return Ok(memberDto);
        }
        [HttpPost]
        public ActionResult AddMember(MemberAddDto memberDto)
        {
            var member = _mapper.Map<Member>(memberDto);
            _memberService.TInsert(member);
            return Ok();
        }
        [HttpPut]
        public ActionResult UpdateMember(MemberUpdateDto memberDto)
        {
            var member = _mapper.Map<Member>(memberDto);
            _memberService.TUpdate(member);
            return Ok();
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteMember(int id) { 
             var member = _memberService.TGetById(id);
            if (member == null) { 
            return NotFound();
            }
            else
            {
                _memberService.TDelete(member);
                return Ok();
            }
        }
    }
}
