using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static LibraryAPIBusinessLayer.BusinessLayer;

namespace LibraryApi.Controllers
{
   // [Route("api/[controller]")]
    [Route("api/SettingsAPI")]

    [ApiController]
    [Authorize(Roles = "Employee")]

    public class SettingsAPIController : ControllerBase
    {
        [HttpPost(Name = "AddSetting")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<SettingDto> AddSetting(SettingDto settingDto)
        {
            if (settingDto == null ||
                settingDto.DefaultBorrowDays < 1 ||
                settingDto.FinePerDay < 0 ||
                settingDto.MaxBorrowBooks < 1)
            {
                return BadRequest("Invalid Setting data.");
            }

            Setting setting = new Setting();

            setting.DefaultBorrowDays = settingDto.DefaultBorrowDays;
            setting.FinePerDay = settingDto.FinePerDay;
            setting.MaxBorrowBooks = settingDto.MaxBorrowBooks;

            if (setting.Save())
            {
                return Ok(setting.SDto);
            }

            return BadRequest("Failed to add Setting.");
        }

        [HttpPut("{id}", Name = "UpdateSetting")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<SettingDto> UpdateSetting(int id, SettingDto settingDto)
        {
            if (settingDto == null ||
                id != settingDto.SettingID ||
                settingDto.DefaultBorrowDays < 1 ||
                settingDto.FinePerDay < 0 ||
                settingDto.MaxBorrowBooks < 1)
            {
                return BadRequest("Invalid Setting data.");
            }

            Setting setting = Setting.Find(id);

            if (setting == null)
                return NotFound($"Setting with ID {id} not found.");

            setting.DefaultBorrowDays = settingDto.DefaultBorrowDays;
            setting.FinePerDay = settingDto.FinePerDay;
            setting.MaxBorrowBooks = settingDto.MaxBorrowBooks;

            if (setting.Save())
                return Ok(setting.SDto);

            return BadRequest("Failed to update Setting.");
        }

        [HttpGet("All", Name = "GetAllSettings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<SettingDto>> GetAllSettings()
        {
            List<SettingDto> settings =
                LibraryAPIBusinessLayer.BusinessLayer.Setting.GetAllSettings();

            if (settings.Count == 0)
                return NotFound("No Settings Found.");

            return Ok(settings);
        }

        [HttpGet("{id}", Name = "GetSettingById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<SettingDto> GetSettingById(int id)
        {
            Setting setting = LibraryAPIBusinessLayer.BusinessLayer.Setting.Find(id);

            if (setting == null)
                return NotFound($"Setting with ID {id} not found.");

            return Ok(setting.SDto);
        }

        [HttpDelete("{id}", Name = "DeleteSetting")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteSetting(int id)
        {
            Setting setting = Setting.Find(id);

            if (setting == null)
                return NotFound($"Setting with ID {id} not found.");

            if (Setting.DeleteSetting(id))
                return Ok($"Setting with ID {id} has been deleted.");

            return BadRequest($"Failed to delete Setting with ID {id}.");
        }

    }
}
