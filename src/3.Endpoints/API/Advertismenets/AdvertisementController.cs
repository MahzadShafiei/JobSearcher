using JobSearcher.Core.RequestResponse.Advertismenets.Commands.Create;
using JobSearcher.Core.RequestResponse.Advertismenets.Commands.Delete;
using JobSearcher.Core.RequestResponse.Advertismenets.Commands.Publish;
using JobSearcher.Core.RequestResponse.Advertismenets.Commands.UnPublish;
using JobSearcher.Core.RequestResponse.Advertismenets.Commands.Update;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetById;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetPagedFilter;
using JobSearcher.Core.RequestResponse.Advertismenets.Queries.GetSelectList;
using Microsoft.AspNetCore.Mvc;
using Zamin.Core.RequestResponse.Queries;
using Zamin.EndPoints.Web.Controllers;

namespace JobSearcher.Endpoints.API.Advertismenets;

[Route("api/[controller]")]

public sealed class AdvertisementController : BaseController
{
    #region Commands
    [HttpPost("Create")]
    public async Task<IActionResult> CreateAdvertisement([FromBody] AdvertisementCreateCommand command)
        => await Create<AdvertisementCreateCommand, int>(command);

    [HttpPut("Update")]
    public async Task<IActionResult> UpdateAdvertisement([FromBody] AdvertisementUpdateCommand command)
        => await Edit(command);

    [HttpDelete("Delete")]
    public async Task<IActionResult> DeleteAdvertisement([FromBody] AdvertisementDeleteCommand command)
        => await Delete(command);

    [HttpDelete("Publish")]
    public async Task<IActionResult> PublishAdvertisement([FromBody] AdvertisementPublishCommand command)
        => await Edit(command);

    [HttpDelete("UnPublish")]
    public async Task<IActionResult> UnPublishAdvertisement([FromBody] AdvertisementUnPublishCommand command)
        => await Edit(command);
    #endregion

    #region Queries
    [HttpGet("GetById")]
    public async Task<IActionResult> GetAdvertisementById([FromQuery] AdvertisementGetByIdQuery query)
        => await Query<AdvertisementGetByIdQuery, AdvertisementQr?>(query);

    [HttpGet("GetSelectList")]
    public async Task<IActionResult> GetAdvertisementSelectList([FromQuery] AdvertisementGetSelectListQuery query)
        => await Query<AdvertisementGetSelectListQuery, List<AdvertisementSelectItemQr>>(query);

    [HttpGet("GetPagedFilter")]
    public async Task<IActionResult> GetAdvertisementPagedFilter([FromQuery] AdvertisementGetPagedFilterQuery query)
        => await Query<AdvertisementGetPagedFilterQuery, PagedData<AdvertisementListItemQr>>(query);
    #endregion
}