using System;

namespace WWCoreLib
{
    /// <summary>
    /// Enumarates types of action that can be done with a connection.
    /// </summary>
    public enum ActionType { Read = 1, Write = 2, Close = 0 }

    /// <summary>
    /// Represents an action that can be done with a connection.
    /// </summary>
    public class WWAction
    {
        /// <summary>
        /// Standart contructor.
        /// </summary>
        /// <param name="t"></param>
        /// <param name="i"></param>
        public WWAction(ActionType t, Object i = null) { Type = t; Item = i; IsDone = false; }

        /// <summary>
        /// Marks action as if it had been already done.
        /// </summary>
        public void Done() { IsDone = true; }

        //properties
        /// <summary>
        /// Get type of the action.
        /// </summary>
        public ActionType Type { get; }

        /// <summary>
        /// Get item which is be used in the action.
        /// </summary>
        public Object Item { get; }

        /// <summary>
        /// Returns true if action is already done.
        /// </summary>
        public Boolean IsDone { get; private set; }
    }
}
