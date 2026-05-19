namespace TrackerLibrary
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class TournamentModel
    {
        public String T_Name { get; set; }
        public decimal EntreeFee { get; set; }
        public List<TeamModel> EnteredTeams { get; set; }
        public List<PrizeModel> Prizes { get; set; }
        public List<List<MatchupModel>> Rounds { get; set; }

        public TournamentModel()
        {
            Prizes = new List<PrizeModel>();
            EnteredTeams = new List<TeamModel>();
            Rounds = new List<List<MatchupModel>>();
        }
    }
}
