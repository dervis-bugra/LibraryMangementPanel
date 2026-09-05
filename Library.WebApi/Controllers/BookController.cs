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
        public async Task<ActionResult> GetAllBooksAsync()
        {
            var books = await _bookService.TGetBooksWithCategoryAsync();
            var bookDtos = _mapper.Map<List<BookDto>>(books);
            return Ok(bookDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetBookAsync(int id)
        {
            var book = await _bookService.TGetByIdAsync(id);
            if (book== null)
            {
                return NotFound();
            }   
            var bookDto = _mapper.Map<BookDto>(book);
            return Ok(bookDto);
        }

        [HttpPost]
        public async Task<ActionResult> AddBookAsync(BookAddDto bookAddDto)
        {
            var book = _mapper.Map<Book>(bookAddDto);
            await _bookService.TInsertAsync(book);
            return CreatedAtAction("GetBook", new { id = book.BookId }, _mapper.Map<BookDto>(book));
        }

        [HttpPut]
        public async Task<ActionResult> UpdateBookAsync(BookUpdateDto bookUpdateDto)
        {
         
            var existingBook = await _bookService.TGetByIdAsync(bookUpdateDto.BookId);
          
            if (existingBook  == null)
            {
                return NotFound();
            }
            _mapper.Map(bookUpdateDto, existingBook);
            await _bookService.TUpdateAsync(existingBook);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBookAsync(int id)
        {
            var book = await _bookService.TGetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            await _bookService.TDeleteAsync(book);
            return NoContent();
        }
    }
}