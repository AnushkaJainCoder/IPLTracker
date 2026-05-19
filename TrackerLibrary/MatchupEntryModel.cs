namespace TrackerLibrary
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class MatchupEntryModel
    {
        /// <summary>
        ///  Represents one team in the Matchup.
        /// </summary>
        public TeamModel Teams { get; set; }

        /// <summary>
        /// Represents scores for the particular team.
        /// </summary>
        public double Score { get; set; }
        /// <summary>
        ///  Represents the matchup that this team came from as the winner.
        /// </summary>
        public MatchupModel ParentMatchup { get; set; }

        public MatchupEntryModel(int s)
        {
            Console.WriteLine();
        }
    }
}
