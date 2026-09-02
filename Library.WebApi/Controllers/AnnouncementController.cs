using AutoMapper;
using Library.BusinessLayer.Abstract;
using Library.EntityLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Library.DtoLayer.Books;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Library.DtoLayer.Announcements;

namespace Library.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AnnouncementController : ControllerBase
    {
        private readonly IAnnouncementService _announcmentService;
        private readonly IMapper _mapper;

        public AnnouncementController(IAnnouncementService announcmentService , IMapper mapper)
        {
            _announcmentService = announcmentService;
            _mapper = mapper;
        }
        [HttpGet]
        public ActionResult GetAllAnnouncments()
        {
            var announcments = _announcmentService.TGetList();
            var announcementDto = _mapper.Map < List<AnnouncementDto>>(announcments);
            return Ok(announcementDto);
        }
        [HttpGet("{id}")]
        public ActionResult GetAnnouncment(int id)
        {
            var announcment = _announcmentService.TGetById(id);
            var announcementDto = _mapper.Map<AnnouncementDto>(announcment);
            return Ok(announcementDto);
        }
        [HttpPost]
        public ActionResult AddAnnouncment(AnnouncementAddDto announcmentdto)
        {
            var announcement = _mapper.Map<Announcement>(announcmentdto);
            _announcmentService.TInsert(announcement);
            return Ok();
        }
        [HttpPut]
        public ActionResult UpdateAnnouncment(AnnouncementUpdateDto announcmentUpdateDto)
        {
            var announcment = _mapper.Map<Announcement>(announcmentUpdateDto);
            _announcmentService.TUpdate(announcment);
            return Ok();
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteAnnouncment(int id)
        {
            var announcment = _announcmentService.TGetById(id);
            if (announcment == null)
            {
                return NotFound();
            }
            _announcmentService.TDelete(announcment);
            return Ok();
        }
    


    }
}
