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
        public async Task<ActionResult> GetAllAnnouncmentsAsync()
        {
            var announcments = await _announcmentService.TGetListAsync();
            var announcementDto = _mapper.Map < List<AnnouncementDto>>(announcments);
            return Ok(announcementDto);
        }
        [HttpGet("{id}")]
        public async Task <ActionResult> GetAnnouncmentAsync(int id)
        {
            var announcment = await _announcmentService.TGetByIdAsync(id);
            var announcementDto = _mapper.Map<AnnouncementDto>(announcment);
            return Ok(announcementDto);
        }
        [HttpPost]
        public async Task<ActionResult> AddAnnouncmentAsync(AnnouncementAddDto announcmentdto)
        {
            var announcement = _mapper.Map<Announcement>(announcmentdto);
            await _announcmentService.TInsertAsync(announcement);
            return Ok();
        }
        [HttpPut]
        public async Task<ActionResult> UpdateAnnouncmentAsync(AnnouncementUpdateDto announcmentUpdateDto)
        {
            var announcment = _mapper.Map<Announcement>(announcmentUpdateDto);
            await _announcmentService.TUpdateAsync(announcment);
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAnnouncmentAsync(int id)
        {
            var announcment = await _announcmentService.TGetByIdAsync(id);
            if (announcment == null)
            {
                return NotFound();
            }
            await _announcmentService.TDeleteAsync(announcment);
            return Ok();
        }
    


    }
}
