using AutoMapper;
using CrudUowTest.Api.Dtos;
using CrudUowTest.Api.Entities;
using CrudUowTest.Api.Repositories.Uow;
using Microsoft.AspNetCore.Mvc;

namespace CrudUowTest.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UserController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellation)
        {
            var result = await _unitOfWork.Users.GetAllAsync(cancellation);
            var dtos = _mapper.Map<List<UserDto>>(result);

            return Ok(dtos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken);

            if (result is null)
            {
                return NotFound();
            }

            var dto = _mapper.Map<UserDto>(result);

            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Add(UserDto userDto, CancellationToken cancellationToken)
        {
            var result = _mapper.Map<User>(userDto);

            await _unitOfWork.Users.AddAsync(result, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resultDto = _mapper.Map<UserDto>(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, resultDto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UserDto userDto, CancellationToken cancellationToken)
        {
            if (id != userDto.Id)
            {
                return BadRequest();
            }

            var result = _mapper.Map<User>(userDto);

            _unitOfWork.Users.Update(result);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken);

            if (user is null)
            {
                return NotFound();
            }

            _unitOfWork.Users.Delete(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}
