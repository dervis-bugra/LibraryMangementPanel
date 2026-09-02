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
        public ActionResult GetAllNewsletterSubscribers()
        {
            var subscribers = _newsletterSubscriberService.TGetList();
            var subscriberDto = _mapper.Map<List<NewsletterSubscriberDto>>(subscribers);
            return Ok(subscriberDto);
        }
        [HttpGet("{id}")]
        public ActionResult GetNewsletterSubscriber(int id)
        {
            var subscriber = _newsletterSubscriberService.TGetById(id);
            var subscriberDto = _mapper.Map<NewsletterSubscriberDto>(subscriber);
            return Ok(subscriberDto);
        }
        [HttpPost]
        public ActionResult AddNewsletterSubscriber(NewsletterSubscriberAddDto subscriberDto)
        {
            var subscriber = _mapper.Map<NewsletterSubscriber>(subscriberDto);
            _newsletterSubscriberService.TInsert(subscriber);
            return Ok();
        }
        [HttpPut]
        public ActionResult UpdateNewsletterSubscriber(NewsletterSubscriberUpdateDto subscriberDto)
        {
            var subscriber = _mapper.Map<NewsletterSubscriber>(subscriberDto);
            _newsletterSubscriberService.TUpdate(subscriber);
            return Ok();
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteNewsletterSubscriber(int id)
        {
            var subscriber = _newsletterSubscriberService.TGetById(id);
            if (subscriber == null)
            {
                return NotFound();
            }
            _newsletterSubscriberService.TDelete(subscriber);
            return Ok();
        }
    }
}
