using AutoMapper;
using Library.BusinessLayer.Abstract;
using Library.DtoLayer.Books;
using Library.EntityLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;

        public BookController(IBookService bookService, IMapper mapper)
        {
            _bookService = bookService;
            _mapper = mapper;
        }

        [HttpGet]
        public ActionResult GetAllBooks()
        {
            var books = _bookService.TGetBooksWithCategory();
            var bookDtos = _mapper.Map<List<BookDto>>(books);
            return Ok(bookDtos);
        }

        [HttpGet("{id}")]
        public ActionResult GetBook(int id)
        {
            var book = _bookService.TGetById(id);
            var bookDto = _mapper.Map<BookDto>(book);
            return Ok(bookDto);
        }

        [HttpPost]
        public ActionResult AddBook(BookAddDto bookAddDto)
        {
            var book = _mapper.Map<Book>(bookAddDto);
            _bookService.TInsert(book);
            return Ok();
        }

        [HttpPut]
        public ActionResult UpdateBook(BookUpdateDto bookUpdateDto)
        {
            var book = _mapper.Map<Book>(bookUpdateDto);
            _bookService.TUpdate(book);
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteBook(int id)
        {
            var book = _bookService.TGetById(id);
            if (book == null)
            {
                return NotFound();
            }
            _bookService.TDelete(book);
            return Ok();
        }
    }
}