using System.Diagnostics;
using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.ApplicationInsights.Extensibility;

namespace ShopApparel.Products.API.Telemetry;

using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.ApplicationInsights.Telemetry;
using System.Diagnostics;
using System;

public sealed class ApplicationInsightsTelemetryInitializer : ITelemetryInitializer
{
    public void Initialize(ITelemetry telemetry)
    {
        var activity = Activity.Current;
        if (activity is null)
        {
            return;
        }

        // Application Insights uses Operation.Id to correlate requests and
        // dependencies. Keep it aligned with the W3C trace ID.
        telemetry.Context.Operation.Id = activity.TraceId.ToString();
        telemetry.Context.Operation.ParentId = activity.ParentSpanId.ToString();

        if (telemetry is ISupportProperties properties)
        {
            properties.Properties["TraceId"] = activity.TraceId.ToString();
            properties.Properties["SpanId"] = activity.SpanId.ToString();
        }
    }
}