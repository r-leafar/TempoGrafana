using OpenTelemetry.Trace;
using System.Diagnostics;

namespace WebApi
{
    public static class ActivitySourceExtensions
    {
        public static Activity? StartTracedActivity(this ActivitySource source, string name, Action<Activity>? configure = null)
        {
            if (!source.HasListeners()) return null;

            var activity = source.StartActivity(name);
            if (activity != null) configure?.Invoke(activity);
            return activity;
        }

        public static T Trace<T>( this ActivitySource source, string name,Func<T> work, Action<Activity, T>? tags = null)
        {
            if (!source.HasListeners()) return work();

            using var activity = source.StartActivity(name);
            try
            {
                T result = work();
                if (activity != null) tags?.Invoke(activity, result);
                return result;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                activity?.AddException(ex);
                throw;
            }
        }
        public static async Task<T> TraceAsync<T>(this ActivitySource source, string name, Func<Task<T>> work,Action<Activity, T>? tags = null)
        {
            if (!source.HasListeners()) return await work();

            using var activity = source.StartActivity(name);
            try
            {
                T result = await work();
                if (activity != null) tags?.Invoke(activity, result);
                return result;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                activity?.AddException(ex);
                throw;
            }
        }
    }
}
