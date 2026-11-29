using System;

namespace FitnessTrackerProject.Models
{
    public class Coach : BaseUser
    {
        private int _userID;
        private string _specialty;
        private string _bio;

        // Get and Set UserID
        public int GetUserID()
        {
            return _userID;
        }

        public void SetUserID(int userID)
        {
            _userID = userID;
        }

        // Get and Set Specialty
        public string GetSpecialty()
        {
            return _specialty;
        }

        public void SetSpecialty(string specialty)
        {
            _specialty = specialty;
        }

        // Get and Set Bio
        public string GetBio()
        {
            return _bio;
        }

        public void SetBio(string bio)
        {
            _bio = bio;
        }

        public Coach()
        {
        }

        public Coach(int userId, string specialty, string bio)
        {
            _userID = userId;
            _specialty = specialty;
            _bio = bio;
        }

        public override string GetUserRole()
        {
            return "Coach";
        }
    }
}