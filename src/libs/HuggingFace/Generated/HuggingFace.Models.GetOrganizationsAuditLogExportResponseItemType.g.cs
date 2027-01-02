
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetOrganizationsAuditLogExportResponseItemType
    {
        /// <summary>
        ///
        /// </summary>
        BillingAwsAdd,
        /// <summary>
        ///
        /// </summary>
        BillingAwsRemove,
        /// <summary>
        ///
        /// </summary>
        BillingCancelSubscription,
        /// <summary>
        ///
        /// </summary>
        BillingCreateCustomer,
        /// <summary>
        ///
        /// </summary>
        BillingEndSubscription,
        /// <summary>
        ///
        /// </summary>
        BillingGcpAdd,
        /// <summary>
        ///
        /// </summary>
        BillingGcpRemove,
        /// <summary>
        ///
        /// </summary>
        BillingMarketplaceApprove,
        /// <summary>
        ///
        /// </summary>
        BillingRemovePaymentMethod,
        /// <summary>
        ///
        /// </summary>
        BillingRenewSubscription,
        /// <summary>
        ///
        /// </summary>
        BillingStartSubscription,
        /// <summary>
        ///
        /// </summary>
        BillingUnCancelSubscription,
        /// <summary>
        ///
        /// </summary>
        BillingUpdatePaymentMethod,
        /// <summary>
        ///
        /// </summary>
        BillingUpdateSubscription,
        /// <summary>
        ///
        /// </summary>
        BillingUpdateSubscriptionPlan,
        /// <summary>
        ///
        /// </summary>
        CollectionCreate,
        /// <summary>
        ///
        /// </summary>
        CollectionDelete,
        /// <summary>
        ///
        /// </summary>
        CollectionUpdateResourceGroup,
        /// <summary>
        ///
        /// </summary>
        JobsCancel,
        /// <summary>
        ///
        /// </summary>
        JobsCreate,
        /// <summary>
        ///
        /// </summary>
        JobsSshAccess,
        /// <summary>
        ///
        /// </summary>
        JobsUpdateExpose,
        /// <summary>
        ///
        /// </summary>
        JobsUpdateLabels,
        /// <summary>
        ///
        /// </summary>
        OauthAppCreate,
        /// <summary>
        ///
        /// </summary>
        OauthAppDelete,
        /// <summary>
        ///
        /// </summary>
        OauthAppMove,
        /// <summary>
        ///
        /// </summary>
        OauthAppSecretDelete,
        /// <summary>
        ///
        /// </summary>
        OauthAppSecretExpire,
        /// <summary>
        ///
        /// </summary>
        OauthAppSecretRotate,
        /// <summary>
        ///
        /// </summary>
        OauthAppUpdate,
        /// <summary>
        ///
        /// </summary>
        OauthToken,
        /// <summary>
        ///
        /// </summary>
        OauthTokenRevoke,
        /// <summary>
        ///
        /// </summary>
        OrgAddUser,
        /// <summary>
        ///
        /// </summary>
        OrgAuditLogExport,
        /// <summary>
        ///
        /// </summary>
        OrgBlogAnalyticsExport,
        /// <summary>
        ///
        /// </summary>
        OrgChangeAccountType,
        /// <summary>
        ///
        /// </summary>
        OrgChangeRole,
        /// <summary>
        ///
        /// </summary>
        OrgCreate,
        /// <summary>
        ///
        /// </summary>
        OrgDelete,
        /// <summary>
        ///
        /// </summary>
        OrgInviteAccept,
        /// <summary>
        ///
        /// </summary>
        OrgInviteEmail,
        /// <summary>
        ///
        /// </summary>
        OrgInviteUser,
        /// <summary>
        ///
        /// </summary>
        OrgJoinAutomatic,
        /// <summary>
        ///
        /// </summary>
        OrgJoinFromDomain,
        /// <summary>
        ///
        /// </summary>
        OrgLeave,
        /// <summary>
        ///
        /// </summary>
        OrgOauthAppApprovalApproved,
        /// <summary>
        ///
        /// </summary>
        OrgOauthAppApprovalDenied,
        /// <summary>
        ///
        /// </summary>
        OrgOauthAppApprovalDisabled,
        /// <summary>
        ///
        /// </summary>
        OrgOauthAppApprovalEnabled,
        /// <summary>
        ///
        /// </summary>
        OrgOauthAppApprovalRequested,
        /// <summary>
        ///
        /// </summary>
        OrgRemoveUser,
        /// <summary>
        ///
        /// </summary>
        OrgRename,
        /// <summary>
        ///
        /// </summary>
        OrgRepoAnalyticsExport,
        /// <summary>
        ///
        /// </summary>
        OrgRestore,
        /// <summary>
        ///
        /// </summary>
        OrgRotateToken,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountCreate,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountDelete,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountTokenCreate,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountTokenDelete,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountTokenInvalidate,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountTokenRotate,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountTokenS3CredentialCreate,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountTokenS3CredentialDelete,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountTokenUpdate,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountTrustedPublisherCreate,
        /// <summary>
        ///
        /// </summary>
        OrgServiceAccountTrustedPublisherDelete,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsGatedRepositories,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsInferenceProviders,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsInferenceProvidersKeysAdd,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsInferenceProvidersKeysRemove,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsInferenceProvidersUsage,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsNetwork,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsNetworkAuthEnforcementDisable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsNetworkAuthEnforcementEnable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsNetworkIpRestrictionDisable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsNetworkIpRestrictionEnable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsProfile,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsPublisherGating,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsRegions,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsResourceGroups,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsSecurity2faDisable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsSecurity2faEnable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsSecurityAutoJoinDisable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsSecurityAutoJoinEnable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsSecurityMembersPrivacyDisable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsSecurityMembersPrivacyEnable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsSecurityRepoVisibility,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsSso,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsSsoDisable,
        /// <summary>
        ///
        /// </summary>
        OrgSettingsSsoEnable,
        /// <summary>
        ///
        /// </summary>
        OrgSsoCredentialAuthorize,
        /// <summary>
        ///
        /// </summary>
        OrgSsoCredentialDeauthorize,
        /// <summary>
        ///
        /// </summary>
        OrgSsoJoin,
        /// <summary>
        ///
        /// </summary>
        OrgSsoLogin,
        /// <summary>
        ///
        /// </summary>
        OrgTokenApprovalAuthorizationRequest,
        /// <summary>
        ///
        /// </summary>
        OrgTokenApprovalAuthorizationRequestAuthorized,
        /// <summary>
        ///
        /// </summary>
        OrgTokenApprovalAuthorizationRequestDenied,
        /// <summary>
        ///
        /// </summary>
        OrgTokenApprovalAuthorizationRequestRevoked,
        /// <summary>
        ///
        /// </summary>
        OrgTokenApprovalDisabled,
        /// <summary>
        ///
        /// </summary>
        OrgTokenApprovalEnabled,
        /// <summary>
        ///
        /// </summary>
        OrgTokenClassicExemptionDisabled,
        /// <summary>
        ///
        /// </summary>
        OrgTokenClassicExemptionEnabled,
        /// <summary>
        ///
        /// </summary>
        OrgTokenFineGrainedDisabled,
        /// <summary>
        ///
        /// </summary>
        OrgTokenFineGrainedEnabled,
        /// <summary>
        ///
        /// </summary>
        OrgTokenRepoScopeDisabled,
        /// <summary>
        ///
        /// </summary>
        OrgTokenRepoScopeEnabled,
        /// <summary>
        ///
        /// </summary>
        OrgUpdateJoinSettings,
        /// <summary>
        ///
        /// </summary>
        OrgUpdateSettings,
        /// <summary>
        ///
        /// </summary>
        RepoAddSecret,
        /// <summary>
        ///
        /// </summary>
        RepoAddSecrets,
        /// <summary>
        ///
        /// </summary>
        RepoAddTrustedPublisher,
        /// <summary>
        ///
        /// </summary>
        RepoAddVariable,
        /// <summary>
        ///
        /// </summary>
        RepoAddVariables,
        /// <summary>
        ///
        /// </summary>
        RepoCreate,
        /// <summary>
        ///
        /// </summary>
        RepoDelete,
        /// <summary>
        ///
        /// </summary>
        RepoDeleteDoi,
        /// <summary>
        ///
        /// </summary>
        RepoDeleteLfsFile,
        /// <summary>
        ///
        /// </summary>
        RepoDisable,
        /// <summary>
        ///
        /// </summary>
        RepoDuplication,
        /// <summary>
        ///
        /// </summary>
        RepoMove,
        /// <summary>
        ///
        /// </summary>
        RepoRemoveDisable,
        /// <summary>
        ///
        /// </summary>
        RepoRemoveSecret,
        /// <summary>
        ///
        /// </summary>
        RepoRemoveSecrets,
        /// <summary>
        ///
        /// </summary>
        RepoRemoveTrustedPublisher,
        /// <summary>
        ///
        /// </summary>
        RepoRemoveVariable,
        /// <summary>
        ///
        /// </summary>
        RepoRemoveVariables,
        /// <summary>
        ///
        /// </summary>
        RepoUpdateResourceGroup,
        /// <summary>
        ///
        /// </summary>
        RepoUpdateSecret,
        /// <summary>
        ///
        /// </summary>
        RepoUpdateSettings,
        /// <summary>
        ///
        /// </summary>
        RepoUpdateVariable,
        /// <summary>
        ///
        /// </summary>
        ResourceGroupAddUsers,
        /// <summary>
        ///
        /// </summary>
        ResourceGroupChangeRole,
        /// <summary>
        ///
        /// </summary>
        ResourceGroupCreate,
        /// <summary>
        ///
        /// </summary>
        ResourceGroupDelete,
        /// <summary>
        ///
        /// </summary>
        ResourceGroupInviteRevoke,
        /// <summary>
        ///
        /// </summary>
        ResourceGroupInviteUser,
        /// <summary>
        ///
        /// </summary>
        ResourceGroupRemoveUsers,
        /// <summary>
        ///
        /// </summary>
        ResourceGroupSettings,
        /// <summary>
        ///
        /// </summary>
        ScheduledJobCreate,
        /// <summary>
        ///
        /// </summary>
        ScheduledJobDelete,
        /// <summary>
        ///
        /// </summary>
        ScheduledJobResume,
        /// <summary>
        ///
        /// </summary>
        ScheduledJobRun,
        /// <summary>
        ///
        /// </summary>
        ScheduledJobSuspend,
        /// <summary>
        ///
        /// </summary>
        ScheduledJobUpdateLabels,
        /// <summary>
        ///
        /// </summary>
        ScheduledJobUpdateSchedule,
        /// <summary>
        ///
        /// </summary>
        SpacesAddStorage,
        /// <summary>
        ///
        /// </summary>
        SpacesRemoveStorage,
        /// <summary>
        ///
        /// </summary>
        SpacesRemoveVolumes,
        /// <summary>
        ///
        /// </summary>
        SpacesSetVolumes,
        /// <summary>
        ///
        /// </summary>
        SpacesSshAccess,
        /// <summary>
        ///
        /// </summary>
        SpacesUpdateDevMode,
        /// <summary>
        ///
        /// </summary>
        SpacesUpdateHardware,
        /// <summary>
        ///
        /// </summary>
        SpacesUpdateSleepTime,
        /// <summary>
        ///
        /// </summary>
        VpsSshAccess,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetOrganizationsAuditLogExportResponseItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetOrganizationsAuditLogExportResponseItemType value)
        {
            return value switch
            {
                GetOrganizationsAuditLogExportResponseItemType.BillingAwsAdd => "billing.aws_add",
                GetOrganizationsAuditLogExportResponseItemType.BillingAwsRemove => "billing.aws_remove",
                GetOrganizationsAuditLogExportResponseItemType.BillingCancelSubscription => "billing.cancel_subscription",
                GetOrganizationsAuditLogExportResponseItemType.BillingCreateCustomer => "billing.create_customer",
                GetOrganizationsAuditLogExportResponseItemType.BillingEndSubscription => "billing.end_subscription",
                GetOrganizationsAuditLogExportResponseItemType.BillingGcpAdd => "billing.gcp_add",
                GetOrganizationsAuditLogExportResponseItemType.BillingGcpRemove => "billing.gcp_remove",
                GetOrganizationsAuditLogExportResponseItemType.BillingMarketplaceApprove => "billing.marketplace_approve",
                GetOrganizationsAuditLogExportResponseItemType.BillingRemovePaymentMethod => "billing.remove_payment_method",
                GetOrganizationsAuditLogExportResponseItemType.BillingRenewSubscription => "billing.renew_subscription",
                GetOrganizationsAuditLogExportResponseItemType.BillingStartSubscription => "billing.start_subscription",
                GetOrganizationsAuditLogExportResponseItemType.BillingUnCancelSubscription => "billing.un_cancel_subscription",
                GetOrganizationsAuditLogExportResponseItemType.BillingUpdatePaymentMethod => "billing.update_payment_method",
                GetOrganizationsAuditLogExportResponseItemType.BillingUpdateSubscription => "billing.update_subscription",
                GetOrganizationsAuditLogExportResponseItemType.BillingUpdateSubscriptionPlan => "billing.update_subscription_plan",
                GetOrganizationsAuditLogExportResponseItemType.CollectionCreate => "collection.create",
                GetOrganizationsAuditLogExportResponseItemType.CollectionDelete => "collection.delete",
                GetOrganizationsAuditLogExportResponseItemType.CollectionUpdateResourceGroup => "collection.update_resource_group",
                GetOrganizationsAuditLogExportResponseItemType.JobsCancel => "jobs.cancel",
                GetOrganizationsAuditLogExportResponseItemType.JobsCreate => "jobs.create",
                GetOrganizationsAuditLogExportResponseItemType.JobsSshAccess => "jobs.ssh_access",
                GetOrganizationsAuditLogExportResponseItemType.JobsUpdateExpose => "jobs.update_expose",
                GetOrganizationsAuditLogExportResponseItemType.JobsUpdateLabels => "jobs.update_labels",
                GetOrganizationsAuditLogExportResponseItemType.OauthAppCreate => "oauth.app.create",
                GetOrganizationsAuditLogExportResponseItemType.OauthAppDelete => "oauth.app.delete",
                GetOrganizationsAuditLogExportResponseItemType.OauthAppMove => "oauth.app.move",
                GetOrganizationsAuditLogExportResponseItemType.OauthAppSecretDelete => "oauth.app.secret.delete",
                GetOrganizationsAuditLogExportResponseItemType.OauthAppSecretExpire => "oauth.app.secret.expire",
                GetOrganizationsAuditLogExportResponseItemType.OauthAppSecretRotate => "oauth.app.secret.rotate",
                GetOrganizationsAuditLogExportResponseItemType.OauthAppUpdate => "oauth.app.update",
                GetOrganizationsAuditLogExportResponseItemType.OauthToken => "oauth.token",
                GetOrganizationsAuditLogExportResponseItemType.OauthTokenRevoke => "oauth.token.revoke",
                GetOrganizationsAuditLogExportResponseItemType.OrgAddUser => "org.add_user",
                GetOrganizationsAuditLogExportResponseItemType.OrgAuditLogExport => "org.audit_log.export",
                GetOrganizationsAuditLogExportResponseItemType.OrgBlogAnalyticsExport => "org.blog_analytics.export",
                GetOrganizationsAuditLogExportResponseItemType.OrgChangeAccountType => "org.change_account_type",
                GetOrganizationsAuditLogExportResponseItemType.OrgChangeRole => "org.change_role",
                GetOrganizationsAuditLogExportResponseItemType.OrgCreate => "org.create",
                GetOrganizationsAuditLogExportResponseItemType.OrgDelete => "org.delete",
                GetOrganizationsAuditLogExportResponseItemType.OrgInviteAccept => "org.invite.accept",
                GetOrganizationsAuditLogExportResponseItemType.OrgInviteEmail => "org.invite.email",
                GetOrganizationsAuditLogExportResponseItemType.OrgInviteUser => "org.invite_user",
                GetOrganizationsAuditLogExportResponseItemType.OrgJoinAutomatic => "org.join.automatic",
                GetOrganizationsAuditLogExportResponseItemType.OrgJoinFromDomain => "org.join.from_domain",
                GetOrganizationsAuditLogExportResponseItemType.OrgLeave => "org.leave",
                GetOrganizationsAuditLogExportResponseItemType.OrgOauthAppApprovalApproved => "org.oauth_app_approval.approved",
                GetOrganizationsAuditLogExportResponseItemType.OrgOauthAppApprovalDenied => "org.oauth_app_approval.denied",
                GetOrganizationsAuditLogExportResponseItemType.OrgOauthAppApprovalDisabled => "org.oauth_app_approval.disabled",
                GetOrganizationsAuditLogExportResponseItemType.OrgOauthAppApprovalEnabled => "org.oauth_app_approval.enabled",
                GetOrganizationsAuditLogExportResponseItemType.OrgOauthAppApprovalRequested => "org.oauth_app_approval.requested",
                GetOrganizationsAuditLogExportResponseItemType.OrgRemoveUser => "org.remove_user",
                GetOrganizationsAuditLogExportResponseItemType.OrgRename => "org.rename",
                GetOrganizationsAuditLogExportResponseItemType.OrgRepoAnalyticsExport => "org.repo_analytics.export",
                GetOrganizationsAuditLogExportResponseItemType.OrgRestore => "org.restore",
                GetOrganizationsAuditLogExportResponseItemType.OrgRotateToken => "org.rotate_token",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountCreate => "org.service_account.create",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountDelete => "org.service_account.delete",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenCreate => "org.service_account.token.create",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenDelete => "org.service_account.token.delete",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenInvalidate => "org.service_account.token.invalidate",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenRotate => "org.service_account.token.rotate",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenS3CredentialCreate => "org.service_account.token.s3_credential.create",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenS3CredentialDelete => "org.service_account.token.s3_credential.delete",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenUpdate => "org.service_account.token.update",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTrustedPublisherCreate => "org.service_account.trusted_publisher.create",
                GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTrustedPublisherDelete => "org.service_account.trusted_publisher.delete",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsGatedRepositories => "org.settings.gated_repositories",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsInferenceProviders => "org.settings.inference_providers",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsInferenceProvidersKeysAdd => "org.settings.inference_providers.keys.add",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsInferenceProvidersKeysRemove => "org.settings.inference_providers.keys.remove",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsInferenceProvidersUsage => "org.settings.inference_providers.usage",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsNetwork => "org.settings.network",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsNetworkAuthEnforcementDisable => "org.settings.network.auth_enforcement.disable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsNetworkAuthEnforcementEnable => "org.settings.network.auth_enforcement.enable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsNetworkIpRestrictionDisable => "org.settings.network.ip_restriction.disable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsNetworkIpRestrictionEnable => "org.settings.network.ip_restriction.enable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsProfile => "org.settings.profile",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsPublisherGating => "org.settings.publisher_gating",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsRegions => "org.settings.regions",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsResourceGroups => "org.settings.resource_groups",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurity2faDisable => "org.settings.security.2fa.disable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurity2faEnable => "org.settings.security.2fa.enable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurityAutoJoinDisable => "org.settings.security.auto_join.disable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurityAutoJoinEnable => "org.settings.security.auto_join.enable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurityMembersPrivacyDisable => "org.settings.security.members_privacy.disable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurityMembersPrivacyEnable => "org.settings.security.members_privacy.enable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurityRepoVisibility => "org.settings.security.repo_visibility",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSso => "org.settings.sso",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSsoDisable => "org.settings.sso.disable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSsoEnable => "org.settings.sso.enable",
                GetOrganizationsAuditLogExportResponseItemType.OrgSsoCredentialAuthorize => "org.sso_credential.authorize",
                GetOrganizationsAuditLogExportResponseItemType.OrgSsoCredentialDeauthorize => "org.sso_credential.deauthorize",
                GetOrganizationsAuditLogExportResponseItemType.OrgSsoJoin => "org.sso_join",
                GetOrganizationsAuditLogExportResponseItemType.OrgSsoLogin => "org.sso_login",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalAuthorizationRequest => "org.token_approval.authorization_request",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalAuthorizationRequestAuthorized => "org.token_approval.authorization_request.authorized",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalAuthorizationRequestDenied => "org.token_approval.authorization_request.denied",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalAuthorizationRequestRevoked => "org.token_approval.authorization_request.revoked",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalDisabled => "org.token_approval.disabled",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalEnabled => "org.token_approval.enabled",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenClassicExemptionDisabled => "org.token_classic_exemption.disabled",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenClassicExemptionEnabled => "org.token_classic_exemption.enabled",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenFineGrainedDisabled => "org.token_fine_grained.disabled",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenFineGrainedEnabled => "org.token_fine_grained.enabled",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenRepoScopeDisabled => "org.token_repo_scope.disabled",
                GetOrganizationsAuditLogExportResponseItemType.OrgTokenRepoScopeEnabled => "org.token_repo_scope.enabled",
                GetOrganizationsAuditLogExportResponseItemType.OrgUpdateJoinSettings => "org.update_join_settings",
                GetOrganizationsAuditLogExportResponseItemType.OrgUpdateSettings => "org.update_settings",
                GetOrganizationsAuditLogExportResponseItemType.RepoAddSecret => "repo.add_secret",
                GetOrganizationsAuditLogExportResponseItemType.RepoAddSecrets => "repo.add_secrets",
                GetOrganizationsAuditLogExportResponseItemType.RepoAddTrustedPublisher => "repo.add_trusted_publisher",
                GetOrganizationsAuditLogExportResponseItemType.RepoAddVariable => "repo.add_variable",
                GetOrganizationsAuditLogExportResponseItemType.RepoAddVariables => "repo.add_variables",
                GetOrganizationsAuditLogExportResponseItemType.RepoCreate => "repo.create",
                GetOrganizationsAuditLogExportResponseItemType.RepoDelete => "repo.delete",
                GetOrganizationsAuditLogExportResponseItemType.RepoDeleteDoi => "repo.delete_doi",
                GetOrganizationsAuditLogExportResponseItemType.RepoDeleteLfsFile => "repo.delete_lfs_file",
                GetOrganizationsAuditLogExportResponseItemType.RepoDisable => "repo.disable",
                GetOrganizationsAuditLogExportResponseItemType.RepoDuplication => "repo.duplication",
                GetOrganizationsAuditLogExportResponseItemType.RepoMove => "repo.move",
                GetOrganizationsAuditLogExportResponseItemType.RepoRemoveDisable => "repo.removeDisable",
                GetOrganizationsAuditLogExportResponseItemType.RepoRemoveSecret => "repo.remove_secret",
                GetOrganizationsAuditLogExportResponseItemType.RepoRemoveSecrets => "repo.remove_secrets",
                GetOrganizationsAuditLogExportResponseItemType.RepoRemoveTrustedPublisher => "repo.remove_trusted_publisher",
                GetOrganizationsAuditLogExportResponseItemType.RepoRemoveVariable => "repo.remove_variable",
                GetOrganizationsAuditLogExportResponseItemType.RepoRemoveVariables => "repo.remove_variables",
                GetOrganizationsAuditLogExportResponseItemType.RepoUpdateResourceGroup => "repo.update_resource_group",
                GetOrganizationsAuditLogExportResponseItemType.RepoUpdateSecret => "repo.update_secret",
                GetOrganizationsAuditLogExportResponseItemType.RepoUpdateSettings => "repo.update_settings",
                GetOrganizationsAuditLogExportResponseItemType.RepoUpdateVariable => "repo.update_variable",
                GetOrganizationsAuditLogExportResponseItemType.ResourceGroupAddUsers => "resource_group.add_users",
                GetOrganizationsAuditLogExportResponseItemType.ResourceGroupChangeRole => "resource_group.change_role",
                GetOrganizationsAuditLogExportResponseItemType.ResourceGroupCreate => "resource_group.create",
                GetOrganizationsAuditLogExportResponseItemType.ResourceGroupDelete => "resource_group.delete",
                GetOrganizationsAuditLogExportResponseItemType.ResourceGroupInviteRevoke => "resource_group.invite.revoke",
                GetOrganizationsAuditLogExportResponseItemType.ResourceGroupInviteUser => "resource_group.invite_user",
                GetOrganizationsAuditLogExportResponseItemType.ResourceGroupRemoveUsers => "resource_group.remove_users",
                GetOrganizationsAuditLogExportResponseItemType.ResourceGroupSettings => "resource_group.settings",
                GetOrganizationsAuditLogExportResponseItemType.ScheduledJobCreate => "scheduled_job.create",
                GetOrganizationsAuditLogExportResponseItemType.ScheduledJobDelete => "scheduled_job.delete",
                GetOrganizationsAuditLogExportResponseItemType.ScheduledJobResume => "scheduled_job.resume",
                GetOrganizationsAuditLogExportResponseItemType.ScheduledJobRun => "scheduled_job.run",
                GetOrganizationsAuditLogExportResponseItemType.ScheduledJobSuspend => "scheduled_job.suspend",
                GetOrganizationsAuditLogExportResponseItemType.ScheduledJobUpdateLabels => "scheduled_job.update_labels",
                GetOrganizationsAuditLogExportResponseItemType.ScheduledJobUpdateSchedule => "scheduled_job.update_schedule",
                GetOrganizationsAuditLogExportResponseItemType.SpacesAddStorage => "spaces.add_storage",
                GetOrganizationsAuditLogExportResponseItemType.SpacesRemoveStorage => "spaces.remove_storage",
                GetOrganizationsAuditLogExportResponseItemType.SpacesRemoveVolumes => "spaces.remove_volumes",
                GetOrganizationsAuditLogExportResponseItemType.SpacesSetVolumes => "spaces.set_volumes",
                GetOrganizationsAuditLogExportResponseItemType.SpacesSshAccess => "spaces.ssh_access",
                GetOrganizationsAuditLogExportResponseItemType.SpacesUpdateDevMode => "spaces.update_dev_mode",
                GetOrganizationsAuditLogExportResponseItemType.SpacesUpdateHardware => "spaces.update_hardware",
                GetOrganizationsAuditLogExportResponseItemType.SpacesUpdateSleepTime => "spaces.update_sleep_time",
                GetOrganizationsAuditLogExportResponseItemType.VpsSshAccess => "vps.ssh_access",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetOrganizationsAuditLogExportResponseItemType? ToEnum(string value)
        {
            return value switch
            {
                "billing.aws_add" => GetOrganizationsAuditLogExportResponseItemType.BillingAwsAdd,
                "billing.aws_remove" => GetOrganizationsAuditLogExportResponseItemType.BillingAwsRemove,
                "billing.cancel_subscription" => GetOrganizationsAuditLogExportResponseItemType.BillingCancelSubscription,
                "billing.create_customer" => GetOrganizationsAuditLogExportResponseItemType.BillingCreateCustomer,
                "billing.end_subscription" => GetOrganizationsAuditLogExportResponseItemType.BillingEndSubscription,
                "billing.gcp_add" => GetOrganizationsAuditLogExportResponseItemType.BillingGcpAdd,
                "billing.gcp_remove" => GetOrganizationsAuditLogExportResponseItemType.BillingGcpRemove,
                "billing.marketplace_approve" => GetOrganizationsAuditLogExportResponseItemType.BillingMarketplaceApprove,
                "billing.remove_payment_method" => GetOrganizationsAuditLogExportResponseItemType.BillingRemovePaymentMethod,
                "billing.renew_subscription" => GetOrganizationsAuditLogExportResponseItemType.BillingRenewSubscription,
                "billing.start_subscription" => GetOrganizationsAuditLogExportResponseItemType.BillingStartSubscription,
                "billing.un_cancel_subscription" => GetOrganizationsAuditLogExportResponseItemType.BillingUnCancelSubscription,
                "billing.update_payment_method" => GetOrganizationsAuditLogExportResponseItemType.BillingUpdatePaymentMethod,
                "billing.update_subscription" => GetOrganizationsAuditLogExportResponseItemType.BillingUpdateSubscription,
                "billing.update_subscription_plan" => GetOrganizationsAuditLogExportResponseItemType.BillingUpdateSubscriptionPlan,
                "collection.create" => GetOrganizationsAuditLogExportResponseItemType.CollectionCreate,
                "collection.delete" => GetOrganizationsAuditLogExportResponseItemType.CollectionDelete,
                "collection.update_resource_group" => GetOrganizationsAuditLogExportResponseItemType.CollectionUpdateResourceGroup,
                "jobs.cancel" => GetOrganizationsAuditLogExportResponseItemType.JobsCancel,
                "jobs.create" => GetOrganizationsAuditLogExportResponseItemType.JobsCreate,
                "jobs.ssh_access" => GetOrganizationsAuditLogExportResponseItemType.JobsSshAccess,
                "jobs.update_expose" => GetOrganizationsAuditLogExportResponseItemType.JobsUpdateExpose,
                "jobs.update_labels" => GetOrganizationsAuditLogExportResponseItemType.JobsUpdateLabels,
                "oauth.app.create" => GetOrganizationsAuditLogExportResponseItemType.OauthAppCreate,
                "oauth.app.delete" => GetOrganizationsAuditLogExportResponseItemType.OauthAppDelete,
                "oauth.app.move" => GetOrganizationsAuditLogExportResponseItemType.OauthAppMove,
                "oauth.app.secret.delete" => GetOrganizationsAuditLogExportResponseItemType.OauthAppSecretDelete,
                "oauth.app.secret.expire" => GetOrganizationsAuditLogExportResponseItemType.OauthAppSecretExpire,
                "oauth.app.secret.rotate" => GetOrganizationsAuditLogExportResponseItemType.OauthAppSecretRotate,
                "oauth.app.update" => GetOrganizationsAuditLogExportResponseItemType.OauthAppUpdate,
                "oauth.token" => GetOrganizationsAuditLogExportResponseItemType.OauthToken,
                "oauth.token.revoke" => GetOrganizationsAuditLogExportResponseItemType.OauthTokenRevoke,
                "org.add_user" => GetOrganizationsAuditLogExportResponseItemType.OrgAddUser,
                "org.audit_log.export" => GetOrganizationsAuditLogExportResponseItemType.OrgAuditLogExport,
                "org.blog_analytics.export" => GetOrganizationsAuditLogExportResponseItemType.OrgBlogAnalyticsExport,
                "org.change_account_type" => GetOrganizationsAuditLogExportResponseItemType.OrgChangeAccountType,
                "org.change_role" => GetOrganizationsAuditLogExportResponseItemType.OrgChangeRole,
                "org.create" => GetOrganizationsAuditLogExportResponseItemType.OrgCreate,
                "org.delete" => GetOrganizationsAuditLogExportResponseItemType.OrgDelete,
                "org.invite.accept" => GetOrganizationsAuditLogExportResponseItemType.OrgInviteAccept,
                "org.invite.email" => GetOrganizationsAuditLogExportResponseItemType.OrgInviteEmail,
                "org.invite_user" => GetOrganizationsAuditLogExportResponseItemType.OrgInviteUser,
                "org.join.automatic" => GetOrganizationsAuditLogExportResponseItemType.OrgJoinAutomatic,
                "org.join.from_domain" => GetOrganizationsAuditLogExportResponseItemType.OrgJoinFromDomain,
                "org.leave" => GetOrganizationsAuditLogExportResponseItemType.OrgLeave,
                "org.oauth_app_approval.approved" => GetOrganizationsAuditLogExportResponseItemType.OrgOauthAppApprovalApproved,
                "org.oauth_app_approval.denied" => GetOrganizationsAuditLogExportResponseItemType.OrgOauthAppApprovalDenied,
                "org.oauth_app_approval.disabled" => GetOrganizationsAuditLogExportResponseItemType.OrgOauthAppApprovalDisabled,
                "org.oauth_app_approval.enabled" => GetOrganizationsAuditLogExportResponseItemType.OrgOauthAppApprovalEnabled,
                "org.oauth_app_approval.requested" => GetOrganizationsAuditLogExportResponseItemType.OrgOauthAppApprovalRequested,
                "org.remove_user" => GetOrganizationsAuditLogExportResponseItemType.OrgRemoveUser,
                "org.rename" => GetOrganizationsAuditLogExportResponseItemType.OrgRename,
                "org.repo_analytics.export" => GetOrganizationsAuditLogExportResponseItemType.OrgRepoAnalyticsExport,
                "org.restore" => GetOrganizationsAuditLogExportResponseItemType.OrgRestore,
                "org.rotate_token" => GetOrganizationsAuditLogExportResponseItemType.OrgRotateToken,
                "org.service_account.create" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountCreate,
                "org.service_account.delete" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountDelete,
                "org.service_account.token.create" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenCreate,
                "org.service_account.token.delete" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenDelete,
                "org.service_account.token.invalidate" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenInvalidate,
                "org.service_account.token.rotate" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenRotate,
                "org.service_account.token.s3_credential.create" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenS3CredentialCreate,
                "org.service_account.token.s3_credential.delete" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenS3CredentialDelete,
                "org.service_account.token.update" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTokenUpdate,
                "org.service_account.trusted_publisher.create" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTrustedPublisherCreate,
                "org.service_account.trusted_publisher.delete" => GetOrganizationsAuditLogExportResponseItemType.OrgServiceAccountTrustedPublisherDelete,
                "org.settings.gated_repositories" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsGatedRepositories,
                "org.settings.inference_providers" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsInferenceProviders,
                "org.settings.inference_providers.keys.add" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsInferenceProvidersKeysAdd,
                "org.settings.inference_providers.keys.remove" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsInferenceProvidersKeysRemove,
                "org.settings.inference_providers.usage" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsInferenceProvidersUsage,
                "org.settings.network" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsNetwork,
                "org.settings.network.auth_enforcement.disable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsNetworkAuthEnforcementDisable,
                "org.settings.network.auth_enforcement.enable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsNetworkAuthEnforcementEnable,
                "org.settings.network.ip_restriction.disable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsNetworkIpRestrictionDisable,
                "org.settings.network.ip_restriction.enable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsNetworkIpRestrictionEnable,
                "org.settings.profile" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsProfile,
                "org.settings.publisher_gating" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsPublisherGating,
                "org.settings.regions" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsRegions,
                "org.settings.resource_groups" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsResourceGroups,
                "org.settings.security.2fa.disable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurity2faDisable,
                "org.settings.security.2fa.enable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurity2faEnable,
                "org.settings.security.auto_join.disable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurityAutoJoinDisable,
                "org.settings.security.auto_join.enable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurityAutoJoinEnable,
                "org.settings.security.members_privacy.disable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurityMembersPrivacyDisable,
                "org.settings.security.members_privacy.enable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurityMembersPrivacyEnable,
                "org.settings.security.repo_visibility" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSecurityRepoVisibility,
                "org.settings.sso" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSso,
                "org.settings.sso.disable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSsoDisable,
                "org.settings.sso.enable" => GetOrganizationsAuditLogExportResponseItemType.OrgSettingsSsoEnable,
                "org.sso_credential.authorize" => GetOrganizationsAuditLogExportResponseItemType.OrgSsoCredentialAuthorize,
                "org.sso_credential.deauthorize" => GetOrganizationsAuditLogExportResponseItemType.OrgSsoCredentialDeauthorize,
                "org.sso_join" => GetOrganizationsAuditLogExportResponseItemType.OrgSsoJoin,
                "org.sso_login" => GetOrganizationsAuditLogExportResponseItemType.OrgSsoLogin,
                "org.token_approval.authorization_request" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalAuthorizationRequest,
                "org.token_approval.authorization_request.authorized" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalAuthorizationRequestAuthorized,
                "org.token_approval.authorization_request.denied" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalAuthorizationRequestDenied,
                "org.token_approval.authorization_request.revoked" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalAuthorizationRequestRevoked,
                "org.token_approval.disabled" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalDisabled,
                "org.token_approval.enabled" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenApprovalEnabled,
                "org.token_classic_exemption.disabled" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenClassicExemptionDisabled,
                "org.token_classic_exemption.enabled" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenClassicExemptionEnabled,
                "org.token_fine_grained.disabled" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenFineGrainedDisabled,
                "org.token_fine_grained.enabled" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenFineGrainedEnabled,
                "org.token_repo_scope.disabled" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenRepoScopeDisabled,
                "org.token_repo_scope.enabled" => GetOrganizationsAuditLogExportResponseItemType.OrgTokenRepoScopeEnabled,
                "org.update_join_settings" => GetOrganizationsAuditLogExportResponseItemType.OrgUpdateJoinSettings,
                "org.update_settings" => GetOrganizationsAuditLogExportResponseItemType.OrgUpdateSettings,
                "repo.add_secret" => GetOrganizationsAuditLogExportResponseItemType.RepoAddSecret,
                "repo.add_secrets" => GetOrganizationsAuditLogExportResponseItemType.RepoAddSecrets,
                "repo.add_trusted_publisher" => GetOrganizationsAuditLogExportResponseItemType.RepoAddTrustedPublisher,
                "repo.add_variable" => GetOrganizationsAuditLogExportResponseItemType.RepoAddVariable,
                "repo.add_variables" => GetOrganizationsAuditLogExportResponseItemType.RepoAddVariables,
                "repo.create" => GetOrganizationsAuditLogExportResponseItemType.RepoCreate,
                "repo.delete" => GetOrganizationsAuditLogExportResponseItemType.RepoDelete,
                "repo.delete_doi" => GetOrganizationsAuditLogExportResponseItemType.RepoDeleteDoi,
                "repo.delete_lfs_file" => GetOrganizationsAuditLogExportResponseItemType.RepoDeleteLfsFile,
                "repo.disable" => GetOrganizationsAuditLogExportResponseItemType.RepoDisable,
                "repo.duplication" => GetOrganizationsAuditLogExportResponseItemType.RepoDuplication,
                "repo.move" => GetOrganizationsAuditLogExportResponseItemType.RepoMove,
                "repo.removeDisable" => GetOrganizationsAuditLogExportResponseItemType.RepoRemoveDisable,
                "repo.remove_secret" => GetOrganizationsAuditLogExportResponseItemType.RepoRemoveSecret,
                "repo.remove_secrets" => GetOrganizationsAuditLogExportResponseItemType.RepoRemoveSecrets,
                "repo.remove_trusted_publisher" => GetOrganizationsAuditLogExportResponseItemType.RepoRemoveTrustedPublisher,
                "repo.remove_variable" => GetOrganizationsAuditLogExportResponseItemType.RepoRemoveVariable,
                "repo.remove_variables" => GetOrganizationsAuditLogExportResponseItemType.RepoRemoveVariables,
                "repo.update_resource_group" => GetOrganizationsAuditLogExportResponseItemType.RepoUpdateResourceGroup,
                "repo.update_secret" => GetOrganizationsAuditLogExportResponseItemType.RepoUpdateSecret,
                "repo.update_settings" => GetOrganizationsAuditLogExportResponseItemType.RepoUpdateSettings,
                "repo.update_variable" => GetOrganizationsAuditLogExportResponseItemType.RepoUpdateVariable,
                "resource_group.add_users" => GetOrganizationsAuditLogExportResponseItemType.ResourceGroupAddUsers,
                "resource_group.change_role" => GetOrganizationsAuditLogExportResponseItemType.ResourceGroupChangeRole,
                "resource_group.create" => GetOrganizationsAuditLogExportResponseItemType.ResourceGroupCreate,
                "resource_group.delete" => GetOrganizationsAuditLogExportResponseItemType.ResourceGroupDelete,
                "resource_group.invite.revoke" => GetOrganizationsAuditLogExportResponseItemType.ResourceGroupInviteRevoke,
                "resource_group.invite_user" => GetOrganizationsAuditLogExportResponseItemType.ResourceGroupInviteUser,
                "resource_group.remove_users" => GetOrganizationsAuditLogExportResponseItemType.ResourceGroupRemoveUsers,
                "resource_group.settings" => GetOrganizationsAuditLogExportResponseItemType.ResourceGroupSettings,
                "scheduled_job.create" => GetOrganizationsAuditLogExportResponseItemType.ScheduledJobCreate,
                "scheduled_job.delete" => GetOrganizationsAuditLogExportResponseItemType.ScheduledJobDelete,
                "scheduled_job.resume" => GetOrganizationsAuditLogExportResponseItemType.ScheduledJobResume,
                "scheduled_job.run" => GetOrganizationsAuditLogExportResponseItemType.ScheduledJobRun,
                "scheduled_job.suspend" => GetOrganizationsAuditLogExportResponseItemType.ScheduledJobSuspend,
                "scheduled_job.update_labels" => GetOrganizationsAuditLogExportResponseItemType.ScheduledJobUpdateLabels,
                "scheduled_job.update_schedule" => GetOrganizationsAuditLogExportResponseItemType.ScheduledJobUpdateSchedule,
                "spaces.add_storage" => GetOrganizationsAuditLogExportResponseItemType.SpacesAddStorage,
                "spaces.remove_storage" => GetOrganizationsAuditLogExportResponseItemType.SpacesRemoveStorage,
                "spaces.remove_volumes" => GetOrganizationsAuditLogExportResponseItemType.SpacesRemoveVolumes,
                "spaces.set_volumes" => GetOrganizationsAuditLogExportResponseItemType.SpacesSetVolumes,
                "spaces.ssh_access" => GetOrganizationsAuditLogExportResponseItemType.SpacesSshAccess,
                "spaces.update_dev_mode" => GetOrganizationsAuditLogExportResponseItemType.SpacesUpdateDevMode,
                "spaces.update_hardware" => GetOrganizationsAuditLogExportResponseItemType.SpacesUpdateHardware,
                "spaces.update_sleep_time" => GetOrganizationsAuditLogExportResponseItemType.SpacesUpdateSleepTime,
                "vps.ssh_access" => GetOrganizationsAuditLogExportResponseItemType.VpsSshAccess,
                _ => null,
            };
        }
    }
}