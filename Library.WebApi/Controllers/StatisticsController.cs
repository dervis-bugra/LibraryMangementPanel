using Library.BusinessLayer.Abstract;
using Library.DtoLayer.Statistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class StatisticsController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;
        private readonly IMemberService _memberService;
        private readonly IAnnouncementService _announcementService;
        private readonly INewsletterSubscriberService _newsletterSubscriberService;
        private readonly IBorrowService _borrowService;

        public StatisticsController(IBookService bookService, ICategoryService categoryService, IMemberService memberService, IAnnouncementService announcementService, INewsletterSubscriberService newsletterSubscriberService, IBorrowService borrowService)
        {
            _bookService = bookService;
            _categoryService = categoryService;
            _memberService = memberService;
            _announcementService = announcementService;
            _newsletterSubscriberService = newsletterSubscriberService;
            _borrowService = borrowService;
        }
        [HttpGet]
        public async Task<ActionResult> GetDashboardStatsAsync()
        {
            var bookCount = await _bookService.TGetCountAsync();
            var categoryCount = await _categoryService.TGetCountAsync();
            var memberCount = await _memberService.TGetCountAsync();
            var announcementCount = await _announcementService.TGetCountAsync();
            var newsletterSubscriberCount = await _newsletterSubscriberService.TGetCountAsync();
            var activeBorrowCount = await _borrowService.TGetActiveBorrowCountAsync();
            var overdueBorrowCount = await _borrowService.TGetOverdueBorrowCountAsync();
            var dashboardStatsDto = new DashboardStatsDto()
            {
                BookCount = bookCount,
                CategoryCount = categoryCount,
                MemberCount = memberCount,
                AnnouncementCount = announcementCount,
                NewsletterSubscriberCount = newsletterSubscriberCount,
                ActiveBorrowCount = activeBorrowCount,
                OverdueBorrowCount = overdueBorrowCount
            };
            return Ok(dashboardStatsDto);
        }

    }
}
