{{- define "dotnet-api.name" -}}
{{ .Chart.Name }}
{{- end }}

{{- define "dotnet-api.fullname" -}}
{{ include "dotnet-api.name" . }}-{{ .Release.Name }}
{{- end }}
