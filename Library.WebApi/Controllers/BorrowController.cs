using AutoMapper;
using Library.BusinessLayer.Abstract;
using Library.DtoLayer.Borrows;
using Library.EntityLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class BorrowController : ControllerBase
    {
        private readonly IBorrowService _borrowService;
        private readonly IMapper _mapper;

        public BorrowController(IBorrowService borrowService,IMapper mapper) 
        {
            _borrowService=borrowService;
            _mapper=mapper;
        }

        [HttpGet]
        public IActionResult GetAllBorrows() 
        {
            var borrows = _borrowService.TGetBorrowsWithDetails();
            var borrowsDto = _mapper.Map<List<BorrowDto>>(borrows);
            return Ok(borrowsDto);

        }
        [HttpGet("{id}")]
        public IActionResult GetBorrow(int id) 
        {
            var borrows = _borrowService.TGetById(id);
            var borrowsDto = _mapper.Map<BorrowDto>(borrows);
            return Ok(borrowsDto);
        }
        [HttpPost]
        public ActionResult AddBorrow(BorrowAddDto borrowAddDto)
        {
            var borrowsDto = _mapper.Map<Borrow>(borrowAddDto);
            try
            {
                _borrowService.TBorrowBook(borrowsDto);
            }
            catch (Exception ex) 
            { 
                return BadRequest(ex.Message); 
            }

           
            return Ok();
        }
        [HttpPut("Return/{id}")]

        public ActionResult ReturnBook(int id)
        {
            
            try 
            {
                _borrowService.TReturnBook(id);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
            return Ok();
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteBorrow(int id) 
        {
            var borrows = _borrowService.TGetById(id);
            if (borrows == null) return NotFound(); 
            _borrowService.TDelete(borrows);
            return Ok();
        }

    }
}
