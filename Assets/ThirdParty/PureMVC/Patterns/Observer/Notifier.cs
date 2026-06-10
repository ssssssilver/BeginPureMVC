/* 
 Union.Framework.PureMVC C# Port by Andy Adamczak <andy.adamczak@puremvc.org>, et al.
 Union.Framework.PureMVC - Copyright(c) 2006-08 Futurescale, Inc., Some rights reserved. 
 Your reuse is governed by the Creative Commons Attribution 3.0 License 
*/

#region Using


using System;
using Union.Framework.PureMVC.Interfaces;
using Union.Framework.PureMVC.Patterns;

#endregion

namespace Union.Framework.PureMVC.Patterns
{
    /// <summary>
    /// A Base <c>INotifier</c> implementation
    /// </summary>
    /// <remarks>
    ///     <para><c>MacroCommand, Command, Mediator</c> and <c>Proxy</c> all have a need to send <c>Notifications</c></para>
    ///     <para>The <c>INotifier</c> interface provides a common method called <c>sendNotification</c> that relieves implementation code of the necessity to actually construct <c>Notifications</c></para>
    ///     <para>The <c>Notifier</c> class, which all of the above mentioned classes extend, provides an initialized reference to the <c>Facade</c> Singleton, which is required for the convienience method for sending <c>Notifications</c>, but also eases implementation as these classes have frequent <c>Facade</c> interactions and usually require access to the facade anyway</para>
    /// </remarks>
	/// <see cref="Patterns.Facade"/>
	/// <see cref="Mediator"/>
	/// <see cref="Proxy"/>
	/// <see cref="SimpleCommand"/>
	/// <see cref="MacroCommand"/>
    public class Notifier : INotifier
    {
		#region Public Methods

		#region INotifier Members

		public virtual void Notify(INotification note)
		{
			m_facade.Notify(note);
		}

		#endregion

		#endregion

		#region Accessors

		/// <summary>
		/// Local reference to the Facade Singleton
		/// </summary>
		protected IFacade Facade
		{
			get { return m_facade; }
		}

		#endregion

		#region Members

		/// <summary>
        /// Local reference to the Facade Singleton
        /// </summary>
		private IFacade m_facade = Patterns.Facade.Instance;

		#endregion
	}
}
