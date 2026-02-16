export interface Organization {
  id: string;
  name: string;
  subscriptionTier: string;
  createdDate: string;
  isActive: boolean;
  settings?: string;
}

export interface CreateOrganizationRequest {
  name: string;
  subscriptionTier?: string;
  settings?: string;
}

export interface UpdateOrganizationRequest {
  name?: string;
  subscriptionTier?: string;
  isActive?: boolean;
  settings?: string;
}
