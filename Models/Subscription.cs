using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Lab4.Models
{
    public class Subscription
    {
        [Key]
        [Column(Order = 1)]
        public int FanId { get; set; }
        [Key]
        [Column(Order = 2)]
        public string SportClubId { get; set; }
        public Fan Fan { get; set; }

        public SportClub SportClub { get; set; }
    }
}
