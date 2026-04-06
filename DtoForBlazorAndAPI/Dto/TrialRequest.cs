using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DtoForBlazorAndAPI.Dto
{

    public class TrialRequest
    {

        public string? Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
