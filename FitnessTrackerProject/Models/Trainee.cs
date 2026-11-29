using System;

namespace FitnessTrackerProject.Models
{
    public class Trainee : BaseUser
    {
        private double _height;
        private double _weight;
        private string _fitnessGoal;
        private int _userID;
        private int _trainerID;

        // Get and Set Height
        public double GetHeight()
        {
            return _height;
        }

        public void SetHeight(double height)
        {
            _height = height;
        }

        // Get and Set Weight
        public double GetWeight()
        {
            return _weight;
        }

        public void SetWeight(double weight)
        {
            _weight = weight;
        }

        // Get and Set FitnessGoal
        public string GetFitnessGoal()
        {
            return _fitnessGoal;
        }

        public void SetFitnessGoal(string fitnessGoal)
        {
            _fitnessGoal = fitnessGoal;
        }

        // Get and Set UserID
        public int GetUserID()
        {
            return _userID;
        }

        public void SetUserID(int userID)
        {
            _userID = userID;
        }

        // Get and Set TrainerID
        public int GetTrainerID()
        {
            return _trainerID;
        }

        public void SetTrainerID(int trainerID)
        {
            _trainerID = trainerID;
        }

        public Trainee()
        {
        }

        public Trainee(double height, double weight, string fitnessGoal, int userID)
        {
            _height = height;
            _weight = weight;
            _fitnessGoal = fitnessGoal;
            _userID = userID;
        }

        public override string GetUserRole()
        {
            return "Trainee";
        }
    }
}