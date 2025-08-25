using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Shared.ChoicesDto;

namespace Shared
{
    public static class CoiceExtention
    { 
        public static Choices ToChoice(this AddUpdateDeletChoiceDtocs dto)
        {
            return new Choices()
            {
                Id = dto.Id,
                IsDeleted = dto.IsDeleted,
                CreatedAt = dto.CreatedAt,
                CreatedBy = dto.CreatedBy,
                UpdatedAt = dto.UpdatedAt,
                UpdatedBy = dto.UpdatedBy,
                IsCorrect = dto.IsCorrect,
                Text = dto.Text,
                QuistionId = dto.QuistionId,

            };
        }
    }
}
