using System;
using System.Collections.Generic;
using System.Text;

namespace game_wrapper_ui
{
    public class ProcessItem
    {
        public string Name { get; set; }
        public int Id { get; set; }

        // This is what the ListBox actually shows
        public override string ToString() => Name;
    }
}
