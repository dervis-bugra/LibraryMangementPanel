using AutoMapper;
using Library.BusinessLayer.Abstract;
using Library.DtoLayer.NewsletterSubscribers;
using Library.EntityLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]

    public class NewsletterSubscriberController : ControllerBase
    {
        private readonly INewsletterSubscriberService _newsletterSubscriberService;
        private readonly IMapper _mapper;
        public NewsletterSubscriberController(INewsletterSubscriberService newsletterSubscriberService,IMapper mapper)
        {
            _newsletterSubscriberService = newsletterSubscriberService;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult> GetAllNewsletterSubscribersAsync()
        {
            var subscribers = await _newsletterSubscriberService.TGetListAsync();
            var subscriberDto = _mapper.Map<List<NewsletterSubscriberDto>>(subscribers);
            return Ok(subscriberDto);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetNewsletterSubscriberAsync(int id)
        {
            var subscriber = await _newsletterSubscriberService.TGetByIdAsync(id);
            if (subscriber == null)
            {
                return NotFound();
            }
            var subscriberDto = _mapper.Map<NewsletterSubscriberDto>(subscriber);
            return Ok(subscriberDto);
        }
        [HttpPost]
        public async Task<ActionResult> AddNewsletterSubscriberAsync(NewsletterSubscriberAddDto subscriberDto)
        {
            var subscriber = _mapper.Map<NewsletterSubscriber>(subscriberDto);
            await _newsletterSubscriberService.TInsertAsync(subscriber);
            return CreatedAtAction("GetNewsletterSubscriber", new {id = subscriber.NewsletterSubscriberID}, _mapper.Map<NewsletterSubscriberDto>(subscriber));
        }
        [HttpPut]
        public async Task<ActionResult> UpdateNewsletterSubscriberAsync(NewsletterSubscriberUpdateDto subscriberDto)
        {
           
            var existingSubscriber = await _newsletterSubscriberService.TGetByIdAsync(subscriberDto.NewsletterSubscriberID);
            if (existingSubscriber == null)
            {
                return NotFound();
            }
            _mapper.Map(subscriberDto, existingSubscriber);
            await _newsletterSubscriberService.TUpdateAsync(existingSubscriber);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteNewsletterSubscriberAsync(int id)
        {
            var subscriber = await _newsletterSubscriberService.TGetByIdAsync(id);
            if (subscriber == null)
            {
                return NotFound();
            }
            await _newsletterSubscriberService.TDeleteAsync(subscriber);
            return NoContent();
        }
    }
}
