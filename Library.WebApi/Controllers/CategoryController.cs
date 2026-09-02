using AutoMapper;
using Library.BusinessLayer.Abstract;
using Library.DtoLayer.Categorys;
using Library.EntityLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Library.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    [Authorize(Roles = "Admin")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService categoryService, IMapper mapper) 
        {
            _categoryService = categoryService;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult> GetAllCategoriesAsync()
        {
          
            var categories = await _categoryService.TGetListAsync();
            var categoryDto = _mapper.Map < List < CategoryDto >>(categories);
            return Ok(categoryDto);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetCategoryAsync(int id)
        {
            var category = await _categoryService.TGetByIdAsync(id);
            var categoryDto = _mapper.Map< CategoryDto > (category);
            return Ok(categoryDto);
        }
        [HttpPost]
        public async Task<ActionResult> AddCategoryAsync(CategoryAddDto categoryDto)
        {
            var category= _mapper.Map<Category>(categoryDto);
            await _categoryService.TInsertAsync(category);
            return Ok();
        }
        [HttpPut]
        public async Task<ActionResult> UpdateCategoryAsync(CategoryUpdateDto categoryDto)
        {
            var category = _mapper.Map< Category >(categoryDto); 
            await _categoryService.TUpdateAsync(category);
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCategoryAsync(int id)
        {
            var category = await _categoryService.TGetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            await _categoryService.TDeleteAsync(category);
            return Ok();
        }
    }
}
