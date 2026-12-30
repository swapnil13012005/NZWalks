using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;
using System.Text.Json;

namespace NZWalks.API.Controllers
{

    //https//localhost:7070/api/regions
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRegionRepositories regionRepositories;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;

        public RegionsController(NZWalksDbContext dbContext, IRegionRepositories regionRepositories,
            IMapper mapper, ILogger<RegionsController> logger)
        {
            this.dbContext = dbContext;
            this.regionRepositories = regionRepositories;
            this.mapper = mapper;
            this.logger = logger;
        }
        // GET All Regions
        //GET : https://localhost:7070/api/regions
        [HttpGet]
        //[Authorize(Roles = "Reader,Writer")]
        public async Task <IActionResult> GetAll()
        {

            //Get Data from database - Domain Models
            var regionsDomain = await regionRepositories.GetAllAsync();

            logger.LogInformation($"Finished GetAllRegions request with data: {JsonSerializer.Serialize(regionsDomain)}");

            //return DTOs
            return Ok(mapper.Map<List<RegionDto>>(regionsDomain));
            
        }

        //GET Region by ID
        //GET: https://localhost:7070/api/regions/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Reader,Writer")]
        public async Task <IActionResult> GetById([FromRoute] Guid id)
        {
            //var region = dbContext.Regions.Find(id);
            //Get region Domain model from database
            var regionDomain = await regionRepositories.GetByIdAsync(id);

            if(regionDomain == null)
            {
                return NotFound();
            }

            //Map Region domain model to region DTO
            var regionDto = mapper.Map<RegionDto>(regionDomain);

            //Return DTO back to client
            return Ok(regionDto);
        }

        //POST to CREATE new Region
        //POST: https://localhost:7070/api/regions
        [HttpPost]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task <IActionResult> Create([FromBody] AddRegionRequstDto addRegionRequstDto)
        {
            //Map DTO to Domain Model
            var regionDomainModel = mapper.Map<Region>(addRegionRequstDto);

            //Use Domain Model to create Region
            regionDomainModel = await regionRepositories.CreateAsync(regionDomainModel);

            //Map Domain Model back to DTO
            var regionDto = mapper.Map<RegionDto>(regionDomainModel);

            return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);
        }

        //Update Region
        //PUT: https://localhost:7070/api/regions/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {
            //Map DTO to Domain Model
            var regionDomainModel = mapper.Map<Region>(updateRegionRequestDto);



            //check if region exist
            regionDomainModel = await regionRepositories.UpdateAsync(id, regionDomainModel);

            if (regionDomainModel == null)
            {
                return NotFound();
            }

            var regionDto = mapper.Map<RegionDto>(regionDomainModel);

            return Ok(regionDto);
        }


        //Delete Region
        //DELETE:https://localhost:7070/api/regions/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Writer")]
        public async Task <IActionResult> Delete([FromRoute] Guid id)
        {
            var regionDomainModel = await regionRepositories.DeleteAsync(id);

            if(regionDomainModel == null)
            {
                return NotFound();
            }

            var regionDto = mapper.Map<RegionDto>(regionDomainModel);

            return Ok(regionDto);
        }
    }
}
