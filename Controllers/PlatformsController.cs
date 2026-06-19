using System;
using System.Collections.Generic;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PlaformSerice.Data;
using PlaformSerice.Dtos;
using PlaformSerice.Models;
using PlaformService.Dtos;

namespace platformService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlatformsController : ControllerBase
    {
        private readonly IPlatFormRepo _platFormRepo;
        private readonly IMapper _mapper;

        public PlatformsController(IPlatFormRepo platFormRepo,IMapper mapper)
        {
            _platFormRepo = platFormRepo;
            _mapper = mapper;
        }


        [HttpGet]
        public ActionResult<IEnumerable<PlatFormReadDto>>GetPlatforms()
        {
            Console.WriteLine("--> Getting Platforms....");
            var platformItem = _platFormRepo.GetAllPlatForms();
            return Ok(_mapper.Map<IEnumerable<PlatFormReadDto>>(platformItem));
        }

         [HttpGet("{id}")]
        public ActionResult<PlatFormReadDto> GetPlatformById(int id)
        {
            var platformModel = _platFormRepo.GetPlatFormById(id);
            if (platformModel == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<PlatFormReadDto>(platformModel));
        }


        [HttpPost]
        public ActionResult<PlatFormReadDto> CreatePlatform([FromBody] PlatFormCreateDto platFormCreateDto)
        {
            var platformModel = _mapper.Map<Platform>(platFormCreateDto);
            _platFormRepo.CreatePlatform(platformModel);
            _platFormRepo.SaveChange();

            return CreatedAtAction(nameof(GetPlatformById), new {Id = platformModel.ID}, _mapper.Map<PlatFormReadDto>(platformModel));
        }

    }
} 
