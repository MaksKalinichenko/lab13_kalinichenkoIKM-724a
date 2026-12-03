using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using lab13_kalinichenkoIKM_724a.Dtos;
using lab13_kalinichenkoIKM_724a.Models;
using lab13_kalinichenkoIKM_724a.Services;

namespace lab13_kalinichenkoIKM_724a.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly ReviewStore _store;

    public ReviewsController(IMapper mapper, ReviewStore store)
    {
        _mapper = mapper;
        _store = store;
    }

    [HttpGet("product/{productId}")]
    public ActionResult<List<ReviewDto>> GetByProduct(int productId)
    {
        var reviews = _store.GetByProduct(productId);
        return Ok(_mapper.Map<List<ReviewDto>>(reviews));
    }

    [HttpGet("{id}")]
    public ActionResult<ReviewDto> GetById(int id)
    {
        var review = _store.GetById(id);
        if (review is null) return NotFound();
        return Ok(_mapper.Map<ReviewDto>(review));
    }

    [HttpPost]
    public ActionResult<ReviewDto> Create([FromBody] ReviewDto dto)
    {
        var review = _mapper.Map<Review>(dto);
        if (review.DateCreated == default)
            review.DateCreated = DateTime.UtcNow;

        _store.Add(review);
        return CreatedAtAction(nameof(GetById), new { id = review.Id },
            _mapper.Map<ReviewDto>(review));
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] ReviewDto dto)
    {
        var review = _mapper.Map<Review>(dto);
        return _store.Update(id, review) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return _store.Delete(id) ? NoContent() : NotFound();
    }
}