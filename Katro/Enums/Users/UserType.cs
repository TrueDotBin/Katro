using Katro.Users;

namespace Katro.Enums.Users
{
    /// <summary>
    /// The type of a <see cref="User"/>.
    /// </summary>
    public enum UserType
    {
        /// <summary>
        /// This user can do everything.
        /// </summary>
        /// <remarks>
        /// With great power comes <b>great responsibility.</b>
        /// </remarks>
        Superuser,

        /// <summary>
        /// This user requires superuser access for sensitive actions.
        /// </summary>
        Normal
    }
}
