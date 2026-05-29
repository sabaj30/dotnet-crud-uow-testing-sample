using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace CrudUowTest.IntegrationTests;

public abstract class CrudApiBaseTest<TCreateDto, TUpdateDto, TId> : IClassFixture<ApiFactory>
{
    protected readonly HttpClient Client;

    protected abstract string ApiUrl { get; }

    protected CrudApiBaseTest(ApiFactory apiFactory)
    {
        Client = apiFactory.CreateClient();
    }

    protected virtual JsonSerializerOptions JsonOptions => new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    protected async Task<HttpResponseMessage> CreateAsync(TCreateDto dto)
    {
        return await Client.PostAsJsonAsync(ApiUrl, dto, JsonOptions);
    }

    protected async Task<TResponseDto> AssertCreateWorks<TResponseDto>(TCreateDto dto)
    {
        var response = await CreateAsync(dto);

        var responseBody = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(
            HttpStatusCode.Created,
            $"Create failed. StatusCode: {response.StatusCode}. Response: {responseBody}"
        );

        var result = JsonSerializer.Deserialize<TResponseDto>(responseBody, JsonOptions);

        result.Should().NotBeNull();

        return result!;
    }

    protected async Task<HttpResponseMessage> GetAllAsync()
    {
        return await Client.GetAsync(ApiUrl);
    }

    protected async Task AssertGetAllWorks()
    {
        var response = await GetAllAsync();

        var responseBody = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(
            HttpStatusCode.OK,
            $"GetAll failed. StatusCode: {response.StatusCode}. Response: {responseBody}"
        );
    }

    protected async Task<HttpResponseMessage> GetByIdAsync(TId id)
    {
        return await Client.GetAsync($"{ApiUrl}/{id}");
    }

    protected async Task<TResponseDto> AssertGetByIdWorks<TResponseDto>(TId id)
    {
        var response = await GetByIdAsync(id);

        var responseBody = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(
            HttpStatusCode.OK,
            $"GetById failed. StatusCode: {response.StatusCode}. Response: {responseBody}"
        );

        var result = JsonSerializer.Deserialize<TResponseDto>(responseBody, JsonOptions);

        result.Should().NotBeNull();

        return result!;
    }

    protected async Task AssertGetByIdNotFound(TId id)
    {
        var response = await GetByIdAsync(id);

        var responseBody = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(
            HttpStatusCode.NotFound,
            $"Expected NotFound but got {response.StatusCode}. Response: {responseBody}"
        );
    }

    protected async Task<HttpResponseMessage> UpdateAsync(TId id, TUpdateDto dto)
    {
        return await Client.PutAsJsonAsync($"{ApiUrl}/{id}", dto, JsonOptions);
    }

    protected async Task AssertUpdateWorks(TId id, TUpdateDto dto)
    {
        var response = await UpdateAsync(id, dto);

        var responseBody = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(
            HttpStatusCode.NoContent,
            $"Update failed. StatusCode: {response.StatusCode}. Response: {responseBody}"
        );
    }

    protected async Task AssertUpdateInvalidDataFails(TId id, TUpdateDto dto)
    {
        var response = await UpdateAsync(id, dto);

        var responseBody = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(
            HttpStatusCode.BadRequest,
            $"Expected BadRequest but got {response.StatusCode}. Response: {responseBody}"
        );
    }

    protected async Task<HttpResponseMessage> DeleteAsync(TId id)
    {
        return await Client.DeleteAsync($"{ApiUrl}/{id}");
    }

    protected async Task AssertDeleteWorks(TId id)
    {
        var response = await DeleteAsync(id);

        var responseBody = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(
            HttpStatusCode.NoContent,
            $"Delete failed. StatusCode: {response.StatusCode}. Response: {responseBody}"
        );
    }
}