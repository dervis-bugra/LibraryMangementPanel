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
        public async Task<IActionResult> GetAllBorrowsAsync() 
        {
            var borrows = await _borrowService.TGetBorrowsWithDetailsAsync();
            var borrowsDto = _mapper.Map<List<BorrowDto>>(borrows);
            return Ok(borrowsDto);

        }
        [HttpGet("{id}")]
        public async Task <IActionResult> GetBorrowAsync(int id) 
        {
            var borrows = await _borrowService.TGetByIdAsync(id);
            if (borrows == null) return NotFound();
            var borrowsDto = _mapper.Map<BorrowDto>(borrows);
            return Ok(borrowsDto);
        }
        [HttpPost]
        public async Task<ActionResult> AddBorrowAsync(BorrowAddDto borrowAddDto)
        {
            var borrowsDto = _mapper.Map<Borrow>(borrowAddDto);
            try
            {
               await _borrowService.TBorrowBookAsync(borrowsDto);
            }
            catch (Exception ex) 
            { 
                return BadRequest(ex.Message); 
            }

           
            return CreatedAtAction("GetBorrow", new { id = borrowsDto.BorrowId }, _mapper.Map<BorrowDto>(borrowsDto));
        }
        [HttpPut("Return/{id}")]

        public async Task <ActionResult> ReturnBookAsync(int id)
        {
            
            try 
            {
                await _borrowService.TReturnBookAsync(id);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBorrowAsync(int id) 
        {
            var borrows = await _borrowService.TGetByIdAsync(id);
            if (borrows == null) return NotFound(); 
            await _borrowService.TDeleteAsync(borrows);
            return NoContent();
        }

    }
}
