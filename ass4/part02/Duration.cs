using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass4.part02
{
    internal class Duration
    {
        public int Hours {  get; set; }
        public int Minutes { get; set; }

        public int Seconds { get; set; }


        public override string ToString()
        {
            return $"Hours : {Hours}, Minutes : {Minutes},Seconds : {Seconds} ";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Duration other = (Duration)obj;
            return Hours == other.Hours
                &&
                    Minutes == other.Minutes &&
                   Seconds == other.Seconds;
        }


        public override int GetHashCode()
        {
            return HashCode.Combine(Hours,Minutes,Seconds);
        }





        public Duration  (int hours, int minutes, int seconds)
        {
            this.Hours = hours;
            this.Minutes = minutes;
            this.Seconds = seconds;
          
        }
        public Duration (int num)
        {
            if (num >= 3600)
            {
                this.Hours = num / 3600;
                this.Minutes = (num % 3600)/60;
                this.Seconds=num-(this.Hours*60*60)+(this.Minutes*60);
            }
            else if (num <3600&& num>60)
            {
                this.Hours = 0;
                this.Minutes = num / 60;
                this.Seconds = num % 60;
            }
            else if (num < 60)
            {
this.Hours = 0;
                this.Minutes = 0;
                this.Seconds = num;
            }
        }
    }



}
