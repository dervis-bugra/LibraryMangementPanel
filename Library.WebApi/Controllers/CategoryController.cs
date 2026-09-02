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
        public ActionResult GetAllCategories()
        {
          
            var categories = _categoryService.TGetList();
            var categoryDto = _mapper.Map < List < CategoryDto >>(categories);
            return Ok(categoryDto);
        }
        [HttpGet("{id}")]
        public ActionResult GetCategory(int id)
        {
            var category = _categoryService.TGetById(id);
            var categoryDto = _mapper.Map< CategoryDto > (category);
            return Ok(categoryDto);
        }
        [HttpPost]
        public ActionResult AddCategory(CategoryAddDto categoryDto)
        {
            var category= _mapper.Map<Category>(categoryDto);
            _categoryService.TInsert(category);
            return Ok();
        }
        [HttpPut]
        public ActionResult UpdateCategory(CategoryUpdateDto categoryDto)
        {
            var category = _mapper.Map< Category >(categoryDto); 
            _categoryService.TUpdate(category);
            return Ok();
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteCategory(int id)
        {
            var category = _categoryService.TGetById(id);
            if (category == null)
            {
                return NotFound();
            }
            _categoryService.TDelete(category);
            return Ok();
        }
    }
}
