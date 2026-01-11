using Microsoft.AspNetCore.Mvc;
using CoinMatter.Application.DTOs;
using System.ComponentModel.DataAnnotations;
// Giúp sửa lỗi AspNetCore, ControllerBase, ApiController
using CoinMatter.Application.Interfaces;
[ApiController]// Thông báo đây là một Controller]
[Route("api/[controller]")]// Địa chỉ để truy cập (Ví dụ: api/village)
public class VillageController: ControllerBase
{
    public readonly IVillageService _villageService;
    public VillageController(IVillageService villageService)=>_villageService = villageService;
    [HttpPost("upgrade")]
        public async Task<IActionResult> Upgrade ([FromBody] UpgradeVillageRequest request)
        {

        try
        {
            
            var result = await _villageService.UpgradeVillageAsync(request.PlayerId, request.VillageId);
            if (result == null)
            {
                return NotFound(new { Message = "Nang cap that bai. Vui long kiem tra lai ID hoac so du " });
            }
             return Ok(result); 
        }
        catch (Exception ex)
        {
            // Xử lý lỗi nếu cần
            return StatusCode(500, new { Message = "Đã xảy ra lỗi trong quá trình nâng cấp.", Details = ex.Message });
        }
       
       
    }
}
